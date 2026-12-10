/*
 * contrast-audit.js - finds text and icons that are hard to read on the screen that is open now.
 * ES5 only, so it runs in IE11 / Edge IE mode as well as in Edge.
 *
 * Run it in the browser console on any VisionPro screen:
 *   - Edge IE mode: run C:\Windows\System32\F12\IEChooser.exe, pick the VisionPro page, open Console.
 *   - Normal Edge: press F12, open Console.
 *   Paste this file (Show-ContrastAudit.ps1 copies it to the clipboard) and press Enter.
 *
 * It measures what is really drawn: the text color, blended with every parent's opacity, against
 * the first solid background behind it. Anything under 3:1 is reported, outlined in red on the page,
 * and listed in a box you can copy (Ctrl+A, Ctrl+C) and send back.
 * Run it again to remove the outlines.
 */
(function () {
    'use strict';
    var MIN = 3.0;                       // WCAG minimum for large text and icons; normal text should be 4.5
    var OUTLINE = 'vp-contrast-audit';

    // Second run: clean up.
    var old = document.getElementById(OUTLINE + '-box');
    if (old) {
        old.parentNode.removeChild(old);
        var marked = document.querySelectorAll('[data-' + OUTLINE + ']');
        for (var m = 0; m < marked.length; m++) {
            marked[m].style.outline = marked[m].getAttribute('data-' + OUTLINE);
            marked[m].removeAttribute('data-' + OUTLINE);
        }
        return 'contrast audit removed';
    }

    function parse(c) {
        var m = /rgba?\(\s*([\d.]+)\s*,\s*([\d.]+)\s*,\s*([\d.]+)(?:\s*,\s*([\d.]+))?\s*\)/.exec(c || '');
        if (!m) { return c === 'transparent' ? [0, 0, 0, 0] : null; }
        return [+m[1], +m[2], +m[3], m[4] === undefined ? 1 : +m[4]];
    }
    function blend(top, bottom, alpha) {      // top over bottom with alpha
        return [0, 1, 2].map(function (i) { return top[i] * alpha + bottom[i] * (1 - alpha); });
    }
    function lum(c) {
        var v = [0, 1, 2].map(function (i) {
            var x = c[i] / 255;
            return x <= 0.03928 ? x / 12.92 : Math.pow((x + 0.055) / 1.055, 2.4);
        });
        return 0.2126 * v[0] + 0.7152 * v[1] + 0.0722 * v[2];
    }
    function ratio(a, b) {
        var x = lum(a), y = lum(b);
        return (Math.max(x, y) + 0.05) / (Math.min(x, y) + 0.05);
    }
    function hex(c) {
        return '#' + [0, 1, 2].map(function (i) { var h = Math.round(c[i]).toString(16); return h.length < 2 ? '0' + h : h; }).join('');
    }
    function path(el) {
        var parts = [];
        for (var e = el; e && e.nodeType === 1 && parts.length < 5; e = e.parentNode) {
            var s = e.tagName.toLowerCase();
            if (e.id) { parts.unshift(s + '#' + e.id); break; }
            var cls = (typeof e.className === 'string' ? e.className : '').replace(/\bng-[\w-]+/g, '').trim();
            if (cls) { s += '.' + cls.split(/\s+/).slice(0, 3).join('.'); }
            parts.unshift(s);
        }
        return parts.join(' > ');
    }
    function visible(el, cs) {
        if (cs.display === 'none' || cs.visibility === 'hidden') { return false; }
        if (!el.offsetWidth && !el.offsetHeight) { return false; }
        var r = el.getBoundingClientRect();
        return r.bottom > 0 && r.right > 0 && r.top < (window.innerHeight || 2000) && r.left < (window.innerWidth || 3000);
    }
    // First solid background behind el (stops at images / video / plugins: those are reported as "unknown").
    function background(el) {
        var layers = [];
        for (var e = el; e && e.nodeType === 1; e = e.parentNode) {
            var t = e.tagName;
            if (t === 'OBJECT' || t === 'EMBED' || t === 'VIDEO' || t === 'CANVAS' || t === 'IMG') { return null; }
            var cs = window.getComputedStyle(e);
            if (cs.backgroundImage && cs.backgroundImage !== 'none' && !/gradient/.test(cs.backgroundImage)) { return null; }
            var b = parse(cs.backgroundColor);
            if (b && b[3] > 0) {
                layers.push(b);
                if (b[3] >= 0.99) { break; }
            }
        }
        var out = [255, 255, 255];
        for (var i = layers.length - 1; i >= 0; i--) { out = blend(layers[i], out, layers[i][3]); }
        return out;
    }
    function opacity(el) {
        var o = 1;
        for (var e = el; e && e.nodeType === 1; e = e.parentNode) { o *= parseFloat(window.getComputedStyle(e).opacity) || 1; }
        return o;
    }
    function hasText(el) {
        for (var n = el.firstChild; n; n = n.nextSibling) {
            if (n.nodeType === 3 && /\S/.test(n.nodeValue)) { return true; }
        }
        return false;
    }
    function isIcon(el) {
        var c = typeof el.className === 'string' ? el.className : '';
        return /\b(absln-font|glyphicon|fa|v-[\w-]+|icon)\b/.test(c) && !el.children.length;
    }

    var found = [], seen = 0;
    var all = document.body.getElementsByTagName('*');
    for (var i = 0; i < all.length; i++) {
        var el = all[i];
        if (/^(SCRIPT|STYLE|NOSCRIPT|OPTION|svg|path)$/i.test(el.tagName)) { continue; }
        var text = hasText(el), icon = !text && isIcon(el);
        if (!text && !icon) { continue; }
        var cs = window.getComputedStyle(el);
        if (!visible(el, cs)) { continue; }
        seen++;
        var fg = parse(icon ? (window.getComputedStyle(el, ':before').color || cs.color) : cs.color);
        var bg = background(el);
        if (!fg || !bg) { continue; }
        var op = opacity(el) * fg[3];
        var drawn = blend(fg, bg, op);
        var r = ratio(drawn, bg);
        if (r >= MIN) { continue; }
        var label = icon ? '[icon ' + (el.className || '').toString().split(/\s+/).slice(0, 3).join(' ') + ']'
                         : (el.textContent || '').replace(/\s+/g, ' ').trim().slice(0, 40);
        found.push({
            ratio: Math.round(r * 100) / 100,
            text: label,
            color: hex(fg) + (fg[3] < 1 ? ' a' + fg[3] : ''),
            opacity: Math.round(op * 100) / 100,
            background: hex(bg),
            inline: (el.getAttribute('style') || '').replace(/\s+/g, ' ').slice(0, 80),
            where: path(el)
        });
        el.setAttribute('data-' + OUTLINE, el.style.outline || '');
        el.style.outline = '2px dashed #E00';
    }

    found.sort(function (a, b) { return a.ratio - b.ratio; });
    var lines = ['VisionPro contrast audit  ' + location.href, 'checked ' + seen + ' visible text/icon elements, ' +
        found.length + ' below ' + MIN + ':1 (ratio | text | color | opacity | background | inline style | element)', ''];
    for (var k = 0; k < found.length; k++) {
        var f = found[k];
        lines.push(f.ratio + ' | ' + f.text + ' | ' + f.color + ' | ' + f.opacity + ' | ' + f.background + ' | ' + f.inline + ' | ' + f.where);
    }

    var box = document.createElement('div');
    box.id = OUTLINE + '-box';
    box.style.cssText = 'position:fixed;right:12px;bottom:12px;width:640px;max-width:90%;z-index:2147483647;background:#fff;' +
        'color:#1B2430;border:2px solid #E00;border-radius:6px;padding:8px;font:12px Segoe UI,Arial,sans-serif;box-shadow:0 4px 16px rgba(0,0,0,.3)';
    var title = document.createElement('div');
    title.style.cssText = 'font-weight:bold;margin-bottom:4px';
    title.appendChild(document.createTextNode(found.length + ' hard-to-read item(s) outlined in red. Copy the text below (Ctrl+A, Ctrl+C). Run the audit again to close.'));
    var ta = document.createElement('textarea');
    ta.style.cssText = 'width:100%;height:180px;font:11px Consolas,monospace;color:#1B2430;background:#fff;border:1px solid #999';
    ta.value = lines.join('\n');
    box.appendChild(title);
    box.appendChild(ta);
    document.body.appendChild(box);
    ta.focus();
    ta.select();
    if (window.console) { console.log(lines.join('\n')); }
    return found.length + ' item(s) below ' + MIN + ':1';
})();
