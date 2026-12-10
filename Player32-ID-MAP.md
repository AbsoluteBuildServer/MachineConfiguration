# Player32 rebrand: old -> new IDs

Generated with the Module_Player32.aip rebrand. The control only answers to these IDs after
vicon_ax.dll / npViconPlayer32.dll are rebuilt with them. Until then the MIME and ProgID rows point to a
CLSID the DLL does not implement, so the browser will not load the control.

| Item | Old | New |
|---|---|---|
| Control CLSID | {f7ab8096-22e3-496d-83ed-c0de3f1cf0c1} | {B3E19401-5B90-4308-8FC8-ADC27780B0F7} |
| Control TypeLib ID | (not listed in the .aip; read from the DLL) | {C927B92D-355D-4493-8196-368CC4B2EC34} |
| ProgID | Vicon.ViconPlayer32.SyncGroup | ABSln.ABSlnPlayer32.SyncGroup |
| Versioned ProgID | Vicon.ViconPlayer32.SyncGroup.<ver> | ABSln.ABSlnPlayer32.SyncGroup.[ProductVersion] |
| ProgID display name | Vicon SyncGroup 32 bit | ABSln SyncGroup 32 bit |
| MIME | (none) | application/vnd.absln.syncgroup, application/abs.visionpro.mediaplayer |
| Module GUID | 82E69B81_B462_4DE6_BE38_B3E9EF7B88E3 | C4342178_4C2D_4035_B04C_CB394C0D36D6 |
| Component GUIDs | 114 existing components | regenerated (new values in Module_Player32.aip) |

## Rebuild checklist for the player source (not in this repo)
1. Change the control CLSID, TypeLib ID and interface IIDs in the .idl / .rc / .def files to the values above
   (IIDs: regenerate, they are not listed here).
2. Change the ProgID strings in DllRegisterServer / the registration script to ABSln.ABSlnPlayer32.SyncGroup.
3. Keep application/vnd.absln.syncgroup and application/abs.visionpro.mediaplayer as the MIME types in the
   control and the web page (Views/index.html basePlayer / eventsFrameworkSync need a classid too).
4. Rebuild vicon_ax.dll and npViconPlayer32.dll, copy them to the PLUGIN_OUT_DIR_32 source folder used in the
   SourcePath rows, then rebuild Module_Player32.aip and ABSlnPlayer_MSI.aip.

## Notes
- Binary file names (vicon_ax.dll, npViconPlayer32.dll, ViconPlayerServer.exe ...) are unchanged on purpose.
- ProductCode/UpgradeCode of ABSlnPlayer_MSI.aip are unchanged, so existing installs can still upgrade.
- The legacy per-user Vicon registration is not removed by this installer; it needs the rebuilt DLL, which knows
  the old IDs, to unregister them.

## Component GUIDs (regenerated for Module_Player32.aip)

| Component | ComponentId |
|---|---|
| Converter | {4FEBCD4C-FFE0-46E9-B8D8-076137345B5D} |
| CwrapperDLL.dll | {06D1E751-77B9-445A-9EAB-879F490F029D} |
| ExportDll.dll | {149232E5-2FCD-4103-8E44-C4E823F60E12} |
| IMV1.dll | {8EE3BC4E-F419-4123-9640-41AA7F94B600} |
| Manufacture_1 | {9EDFA823-A8AB-4682-9632-CD190E77938E} |
| Path_2 | {BEF5F7BA-869B-4660-9E7C-511AB5E6A6D9} |
| Player32 | {A8F89BF5-4C69-4019-9B37-F46F71E8F22A} |
| PlayerUI.dll | {7024BA2B-F716-4054-B988-073511DFE0D7} |
| Qt5Core.dll | {FC3C7FC6-D74F-4515-AADB-32879C807114} |
| Qt5Gui.dll | {D95AAAE2-7997-4C41-8809-D010198DF254} |
| Qt5Network.dll | {B5D68015-68F3-40C9-A151-1FD690F43E59} |
| Qt5WebSockets.dll | {C39B483B-8496-4563-8E65-3D55033F9D95} |
| Qt5Widgets.dll | {A13522A6-3AFE-416B-9410-553329F748F1} |
| Software | {15805BB3-5EEB-432B-A6EC-E456E7B3919D} |
| VMSConnector.dll | {22DA2328-9941-4C07-9B3E-C025074FAF36} |
| Version | {BF572B20-5DB1-49E1-A7A5-7AAA8D941FFE} |
| ViconPlayerServer.exe | {B4D7CA56-3859-4C71-8390-88EFD4B86477} |
| ViconRepositoryDll.dll | {F0666D3B-71B2-4ABF-A172-627149D27299} |
| access | {7757E600-971C-4562-8AA2-CD673C1E5955} |
| audio_filter | {BA827B34-0A61-465B-9B18-F67A002BDE46} |
| audio_mixer | {DC9077A4-1356-4225-A022-7925AA9BF051} |
| audio_output | {AF5259CE-9DAC-4860-AEAD-7BB4842126C0} |
| avcodec56.dll | {6DA0C4A2-757F-4608-B252-20FA4F0020E4} |
| avfilter5.dll | {A0F38F01-9B52-4F7F-A2C5-D25E8E5FE720} |
| avformat56.dll | {B62A65F0-11AE-4E69-BA47-17FFC707ECD9} |
| avutil54.dll | {F638162F-FF15-402C-992D-6E1EDF6295CD} |
| bg.qm | {664BF3DC-C223-45B0-B17F-97192494921D} |
| codec | {E7F0C9EB-8B52-47A2-815B-524DFADE7CDF} |
| cur | {113453F0-2771-41BB-B060-71B4AAD7F45F} |
| cursor1.cur | {52A90272-027D-4D5A-A392-59B3BFBB71A8} |
| demux | {A2A2C642-B3FB-4392-944B-B06C36CEF14D} |
| libadjust_plugin.dll | {0C9DFD2F-F91E-44F1-A098-D4C6A1D63A11} |
| libamem_plugin.dll | {1B23CD79-4E83-4EBA-9D87-3E21B726E2CC} |
| libanalytics_plugin.dll | {D4BA4F7B-023E-431F-95B1-427C18C695A7} |
| libaudio_format_plugin.dll | {8C3BF4CD-FE82-48D7-96D1-3D3B61939977} |
| libavcodec_plugin.dll | {65F5230E-C375-48A3-AA46-8CD49D1A0B49} |
| libchain_plugin.dll | {2445EEC7-2D5C-4DAB-B556-209E937B150F} |
| libdeinterlace_plugin.dll | {8F6070E7-F54B-4C85-BA4F-58905E370AB1} |
| libdirect2d_plugin.dll | {4B750432-2AAA-4FA1-B0F0-EB7740878208} |
| libdirect3d11_plugin.dll | {E3299F03-01E8-40DC-B031-251CCD3C40B4} |
| libdirect3d9_plugin.dll | {F86D76A6-E7B1-4A65-93A1-E5816F74856E} |
| libdirectdraw_plugin.dll | {7D0F1160-29C0-4439-9492-FEEB3A317AE3} |
| libdirectsound_plugin.dll | {2A420E27-4411-452F-AB3B-907C2CE77773} |
| libdrawable_plugin.dll | {A0817D53-8580-48FF-95E2-46E46FDDFBA5} |
| libeay32.dll | {ABE713C7-6C14-4CD5-82B0-9FF045E08B95} |
| libeay32.dll_1 | {6BB9C108-8DEA-493C-818C-51777AF5B9AC} |
| libfaad_plugin.dll | {DFC7E49E-5AE1-4087-A642-4ABD3CC7E93B} |
| libfilesystem_plugin.dll | {1A3B397B-F518-4555-B03D-F6DFBACA60FE} |
| libfloat_mixer_plugin.dll | {B07E4D9D-6DB5-4619-A938-7A970287F7FB} |
| libfreetype_plugin.dll | {05445CDA-2C40-4147-B651-ED95E54C54D6} |
| libg711_plugin.dll | {964F9FE9-C84C-4DFE-8DAE-DD923C2F5293} |
| libgrey_yuv_plugin.dll | {006756DE-AA19-46E8-9825-940317607166} |
| libi420_rgb_mmx_plugin.dll | {F81029F7-3077-40CC-8842-2B3CC2EF90B6} |
| libi420_rgb_plugin.dll | {EE4C48AD-5FFC-47A3-8171-A2ADBF9FA68D} |
| libi420_rgb_sse2_plugin.dll | {BB9A97FC-5F92-4757-B988-B8212D174174} |
| libi420_yuy2_mmx_plugin.dll | {D04C07B5-6532-4FD2-954D-CD1E5AF7D940} |
| libi420_yuy2_plugin.dll | {9024D6FD-1FD6-40FA-B913-09085DCEF54F} |
| libi420_yuy2_sse2_plugin.dll | {3C1BB11C-D632-4276-AB21-51D9188104EC} |
| libi422_i420_plugin.dll | {7D1143BB-F032-43FE-ABC8-F2896FD5B767} |
| libi422_yuy2_mmx_plugin.dll | {D3E91292-6CFC-4A1A-B919-62CD6EDBF36A} |
| libi422_yuy2_plugin.dll | {B28910D8-0872-486D-90DB-8081238AE0AE} |
| libi422_yuy2_sse2_plugin.dll | {79B84C71-1F1C-467B-B48C-7C76CC894EE8} |
| libinteger_mixer_plugin.dll | {B0144819-DE4B-48A2-8643-7A454CBF331B} |
| liblive555_plugin.dll | {8DE9B81C-63CF-446F-9054-F677E4671840} |
| liblogo_plugin.dll | {CA41790D-6A80-4025-B3BE-D4007C90DCF5} |
| liblpcm_plugin.dll | {58B3796A-EDF5-4EB1-999E-812E61A950DE} |
| liblua_plugin.dll | {A0FB2727-B71A-4E36-ADEE-4A63F601518F} |
| liblumamask_plugin.dll | {2AE5AB53-64E1-4DD3-9070-28303F72D37D} |
| libmarq_plugin.dll | {6543BF53-6E18-457C-9E90-4587FCCEC6C8} |
| libmmdevice_plugin.dll | {B87CD73F-9F96-4304-9966-3A3CEC33DB20} |
| libmp4_plugin.dll | {5EF0370B-10CA-4E87-86A3-1777517ADB16} |
| libmpeg_audio_plugin.dll | {353C3E7E-C1B1-4CEF-AE4D-49CAD458B6D0} |
| libpacketizer_h264_plugin.dll | {B0740DBB-BF0E-4CF9-8501-D7E207D7AC07} |
| libpacketizer_hevc_plugin.dll | {4C79D27E-0CC9-490C-AADF-4A5655067C68} |
| libpacketizer_mpeg4audio_plugin.dll | {90917AB0-DAA3-49E5-823F-99A51E8ED0E8} |
| libpacketizer_mpeg4video_plugin.dll | {817CB738-7384-4F83-8CD4-1BA433005DC9} |
| libpacketizer_mpegvideo_plugin.dll | {71CF19C1-A088-41D2-BBED-1570C0F011EA} |
| libprivacymask_plugin.dll | {78E4383A-E03C-4922-A686-40148CDA426A} |
| librv32_plugin.dll | {AC6EA45F-E76F-4E20-93FB-F83D772F002C} |
| libsamplerate_plugin.dll | {03411356-579A-4BC7-A7D3-6F508BF3F04F} |
| libscale_plugin.dll | {9241D04E-8834-4944-9B89-20A2AA2F5683} |
| libscaletempo_plugin.dll | {36E82D4F-AEA1-432C-8ACC-0A70CAE8054E} |
| libsubtitle_plugin.dll | {65993605-5938-40F2-88D9-71084F3BD5D9} |
| libswscale_plugin.dll | {1D707809-14C6-41E2-8D54-C3C55EA3A049} |
| libtrivial_channel_mixer_plugin.dll | {A21E8EB2-EDAF-4BFA-B4D0-BDAD1C83B73C} |
| libviconive_plugin.dll | {1E92ABC0-B977-4930-9EA9-E45E01EE41DE} |
| libviconmagnify_plugin.dll | {0F393AAE-0CAC-486A-B06C-69BDB3F497E2} |
| libvlc.dll | {A9A33E02-EA35-4F1E-A7A7-FF1482AC7A58} |
| libvlccore.dll | {80C09308-5431-466E-B5C4-187E917AA5B3} |
| libvmem_plugin.dll | {8BCB3D4C-036F-4894-8075-DE0C0E40FF9C} |
| libwasapi_plugin.dll | {93C5B89D-46E1-4320-879F-5BD1836614AD} |
| libwaveout_plugin.dll | {3B0B79AA-AB5A-4865-91AD-712EEBA5EDB7} |
| libxml_plugin.dll | {27000AC1-988A-445D-B8AB-577CC54023E4} |
| libyuvp_plugin.dll | {796328CE-0B7F-408E-8635-22DCF9AAA5D4} |
| libyuy2_i420_plugin.dll | {6F84225E-1904-4C7F-9C84-E547653A5097} |
| libyuy2_i422_plugin.dll | {633CA8FF-53BD-412A-919D-A47913CF5E9B} |
| lua | {33F67C42-F739-4AAD-8011-26518A5582BF} |
| misc | {443AC96D-5439-4545-B75C-7623120AD4B5} |
| npViconPlayer32.dll | {3306925C-0746-4E10-858A-A4E1597482A6} |
| packetizer | {D01C9C62-4258-428C-B5FE-E59FAFCB4110} |
| platforms | {4832BF26-5FAA-45D2-89E3-32A997217269} |
| plugins | {14054B77-81F6-41BF-81C5-0A8B2F602F31} |
| plugins.dat | {D7B4C986-1195-43CB-B435-91BA06D3ECA8} |
| qwindows.dll | {A008BEDA-F6BA-43F9-A633-5FEC82001D0F} |
| ssleay32.dll | {742A35FB-45CD-47B3-88C9-04789CCB8C2A} |
| ssleay32.dll_1 | {42451205-ABD5-48C7-AEC7-03504238C94D} |
| swresample1.dll | {80AD7F64-A7A8-439C-854B-B48E080DF071} |
| swscale3.dll | {6E0BA911-EBCB-41BA-A631-8F308FE0B441} |
| text_renderer | {0CF59D47-4AC0-4610-854E-4809C7DA0FD9} |
| tr | {4C1F19BF-4466-43E7-8925-F07B333073AC} |
| vicon_ax.dll | {A3FB2B16-BF88-4369-A54F-F17594E35A9B} |
| video_chroma | {18205818-AB27-476E-8305-96F91BA8CE2F} |
| video_filter | {81373911-5223-437C-BD1A-FCD97B3FB3AE} |
| video_output | {A6B88357-457D-4AE7-94A3-D0D86CFFB53B} |
| ABSln_MIME_Sync | {91B1162E-32E6-435D-8E90-1A772D859AC7} |
| ABSln_MIME_Media | {CBF7DA3E-0B5B-4478-9504-DD4E2236BDE5} |
| ABSln_ProgID | {5ED5489B-0885-4100-829B-F3978ECE4825} |
