@echo off
setlocal

set OUT=%~dp0temporal-certs
set NAMESPACE=cbs-test

echo.
echo Deleting existing secrets (if any)...
kubectl delete secret temporal-tls-server temporal-tls-client -n %NAMESPACE% 2>nul

echo.
echo Creating temporal-tls-server secret...
kubectl create secret generic temporal-tls-server ^
  --namespace %NAMESPACE% ^
  --from-file=ca.crt=%OUT%\ca.crt ^
  --from-file=server.crt=%OUT%\server.crt ^
  --from-file=server.key=%OUT%\server.key
if errorlevel 1 ( echo ERROR: Failed to create temporal-tls-server secret & exit /b 1 )

echo.
echo Creating temporal-tls-client secret...
kubectl create secret generic temporal-tls-client ^
  --namespace %NAMESPACE% ^
  --from-file=ca.crt=%OUT%\ca.crt ^
  --from-file=client.crt=%OUT%\client.crt ^
  --from-file=client.key=%OUT%\client.key
if errorlevel 1 ( echo ERROR: Failed to create temporal-tls-client secret & exit /b 1 )

echo.
echo ============================================================
echo  Done! Secrets recreated in namespace: %NAMESPACE%
echo ============================================================
kubectl get secret temporal-tls-server temporal-tls-client -n %NAMESPACE%

endlocal