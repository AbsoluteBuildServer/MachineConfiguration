
on error resume next

const HIDE_WINDOW = 0

sub Delay()

    dim shell, delaySeconds, waitForExit

    delaySeconds = GetProperty("delaySeconds", 0)
    waitForExit = true

    set shell = CreateObject("WScript.Shell")
    shell.Run "cmd /c ping -n " & delaySeconds & " 127.0.0.1>nul 2>&1 || ping -n " & delaySeconds & " ::1>null 2>&1", HIDE_WINDOW, waitForExit

end sub

sub TaskKill()

    dim shell, processName, waitForExit

    processName = GetProperty("processName", "")
    waitForExit = cbool(GetProperty("waitForExit", true))

    set shell = CreateObject("WScript.Shell")
    shell.Run "taskkill /F /IM " & processName, HIDE_WINDOW, waitForExit

end sub

sub RegisterDll()

    dim shell, file, waitForExit

    file = GetProperty("file", "")
    waitForExit = cbool(GetProperty("waitForExit", true))

    set shell = CreateObject("WScript.Shell")
    shell.Run "regsvr32.exe /s " & file, HIDE_WINDOW, waitForExit

end sub

sub UnregisterDll()

    dim shell, file, waitForExit

    file = GetProperty("file", "")
    waitForExit = cbool(GetProperty("waitForExit", true))

    set shell = CreateObject("WScript.Shell")
    shell.Run "regsvr32.exe /u /s " & file, HIDE_WINDOW, waitForExit

end sub

sub DeleteFolder()

    dim path, onlyIfEmpty
    dim fso, folder

    path = GetProperty("path", "")
    onlyIfEmpty = GetProperty("onlyIfEmpty", true)

    if len(path) = 0 then
        exit sub
    end if

    if mid(path, len(path)) = "\" then
        path = left(path, len(path)-1)
    end if 

    set fso = CreateObject("Scripting.FileSystemObject")
    if fso.FolderExists(path) then

        if onlyIfEmpty = "true" then

            set folder = fso.GetFolder(path)
            
            if folder.Files.Count = 0 and _
               folder.SubFolders.Count = 0 then
	            
                fso.DeleteFolder path, true

                if err.number <> 0 then
                    LogError
                end if

            end if

        else

	        fso.DeleteFolder path, true

            if err.number <> 0 then
                LogError
            end if

        end if

    end if

end sub


function GetProperty(propertyName, defaultValue)

    dim data, value

    data = Session.Property("CustomActionData")
    value = ""

    if len(data) > 0 then

        for each item in split(data, ";")

            if instr(1, item, propertyName & "=") then
                value = Replace(item, propertyName & "=", "")
                exit for
            end if

        next

    end if

    if value = "" then
        Log propertyName & "=" & defaultValue & " (default value)"
        GetProperty = defaultValue
    else
        Log propertyName & "=" & value
        GetProperty = value
    end if

end function

sub Log(message)

    Const MsgType = &H04000000
    Set rec = Installer.CreateRecord(1)
    rec.StringData(1) = cstr(message)
    Session.Message MsgType, rec

end sub

sub LogError()

    Const MsgType = &H04000000
    Set rec = Installer.CreateRecord(3)
    rec.StringData(1) = "Error: " & cstr(err.number)
    rec.StringData(2) = "Description: " & cstr(err.Description)
    rec.StringData(3) = "Source: " & cstr(err.Source)
    Session.Message MsgType, rec

end sub
