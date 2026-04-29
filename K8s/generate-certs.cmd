@echo off
setlocal

set OPENSSL="C:\Program Files\FireDaemon OpenSSL 4\bin\openssl.exe"
set OUT=%~dp0temporal-certs
set NAMESPACE=cbs-test

if not exist %OUT% mkdir %OUT%
cd /d %OUT%

echo.
echo [1/7] Generating CA key and certificate...
%OPENSSL% genrsa -out ca.key 4096
%OPENSSL% req -x509 -new -nodes -key ca.key -sha256 -days 3650 -subj "/CN=Temporal CA" -out ca.crt
if errorlevel 1 ( echo ERROR: CA generation failed & exit /b 1 )

echo.
echo [2/7] Generating server key and certificate (SAN=temporal-server)...
echo subjectAltName=DNS:temporal-server,DNS:localhost > server_ext.cnf
%OPENSSL% genrsa -out server.key 2048
%OPENSSL% req -new -key server.key -subj "/CN=temporal-server" -out server.csr
%OPENSSL% x509 -req -in server.csr -CA ca.crt -CAkey ca.key -CAcreateserial -sha256 -days 825 -extfile server_ext.cnf -out server.crt
if errorlevel 1 ( echo ERROR: Server cert generation failed & exit /b 1 )

echo.
echo [3/7] Generating client key and certificate...
%OPENSSL% genrsa -out client.key 2048
%OPENSSL% req -new -key client.key -subj "/CN=temporal-client" -out client.csr
%OPENSSL% x509 -req -in client.csr -CA ca.crt -CAkey ca.key -CAcreateserial -sha256 -days 825 -out client.crt
if errorlevel 1 ( echo ERROR: Client cert generation failed & exit /b 1 )

echo.
echo [4/7] Verifying certificate chains...
%OPENSSL% verify -CAfile ca.crt server.crt
%OPENSSL% verify -CAfile ca.crt client.crt


endlocal
