' start_wallie.vbs
' Launches Wallie silently (no console window).
' Place this file in the wallie folder and run it directly,
' or point a startup shortcut at it.

Dim oFSO, oShell, strDir

Set oFSO   = CreateObject("Scripting.FileSystemObject")
Set oShell = CreateObject("WScript.Shell")

' Resolve the directory that contains this script
strDir = oFSO.GetParentFolderName(WScript.ScriptFullName)

' Run pythonw so no console window appears; window style 0 = hidden
oShell.Run "pythonw """ & strDir & "\wallie.py""", 0, False

Set oShell = Nothing
Set oFSO   = Nothing
