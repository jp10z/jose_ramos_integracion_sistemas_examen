@echo off
set "JAVA_HOME=C:\herramientas\jdk-21"
set "AUKAN_LOG_DIR=C:\AukanGym\logs"
call "%~dp0..\java\bridge-artemis\build\install\bridge-artemis\bin\bridge-artemis.bat" %*
