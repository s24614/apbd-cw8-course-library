$bin = "C:\Users\qsn\Documents\apbd\cw8\CourseLibrary\bin\Debug\net10.0"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://localhost:5399"
$log = "C:\Users\qsn\Documents\apbd\cw8\CourseLibrary\app_run.log"
$proc = Start-Process -FilePath "dotnet" -ArgumentList "CourseLibrary.dll" -WorkingDirectory $bin -WindowStyle Hidden -PassThru -RedirectStandardOutput $log -RedirectStandardError "C:\Users\qsn\Documents\apbd\cw8\CourseLibrary\app_err.log"
"PID=$($proc.Id)"
$ok = $false
foreach ($i in 1..30) {
    Start-Sleep -Seconds 1
    try { $r = Invoke-WebRequest -Uri "http://localhost:5399/Books" -UseBasicParsing -TimeoutSec 3; $ok = $true; break } catch {}
}
"started=$ok"
