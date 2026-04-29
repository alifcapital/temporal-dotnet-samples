@echo off
setlocal

set NAMESPACE=cbs-test

echo.
echo Deleting temporal-server and temporal-ui deployments if exists...
kubectl delete -f Deployments/TemporalWithoutTls.yaml
kubectl delete -f Deployments/TemporalService.yaml

echo Creating temporal-server and temporal-ui deployments...
kubectl apply -f Deployments/TemporalWithoutTls.yaml
kubectl apply -f Deployments/TemporalService.yaml

endlocal