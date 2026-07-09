@echo off
setlocal enabledelayedexpansion

rem 获取当前路径
set CurrentDir=%cd%

rem 设置单独的路径变量
set ProtoGenToolPath=Assets\Plugins

rem 拼接ProtoGen路径和输出路径
set ProtoGenPath=%CurrentDir%\%ProtoGenToolPath%\ProtoGen\protogen.exe
set ProtoDir=%CurrentDir%\%ProtoGenToolPath%\proto
set OutputDir=%CurrentDir%\%ProtoGenToolPath%\cs

echo.
echo [Info] 当前路径: %CurrentDir%
echo [Info] ProtoGen路径: %ProtoGenPath%
echo [Info] Proto文件夹: %ProtoDir%
echo [Info] 输出文件夹: %OutputDir%
echo.

rem 输出proto目录下的文件列表
echo [Debug] proto文件夹下的文件：
dir /b %ProtoDir%\*.proto

rem 遍历proto文件夹中的所有.proto文件
for /f "delims=" %%i in ('dir /b %ProtoDir%\*.proto') do (
    echo [Debug] 处理文件: %%i
    "%ProtoGenPath%" -i:%ProtoDir%\%%i -o:%OutputDir%\%%~ni.cs -ns:ProtoData
    echo [Done] 已生成: %%~ni.cs
    echo.
)

echo 所有proto文件处理完毕！
pause
