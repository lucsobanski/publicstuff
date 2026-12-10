@echo off
setlocal
set "OUT=%TEMP%\Entra-WHfB-diagnostics.txt"
(
echo === Entra / WHfB read-only diagnostics ===
echo Date: %DATE% %TIME%
echo === Windows version ===
ver
reg query "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion" /v CurrentBuildNumber
reg query "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion" /v UBR
echo === Selected device and user status ===
dsregcmd /status | findstr /I /C:"AzureAdJoined" /C:"DomainJoined" /C:"DeviceAuthStatus" /C:"TpmProtected" /C:"KeyProvider" /C:"NgcSet" /C:"WamDefaultSet" /C:"AzureAdPrt " /C:"CloudTgt" /C:"OnPremTgt"
echo === TPM ===
tpmtool getdeviceinformation
echo === WHfB policy ===
reg query "HKLM\SOFTWARE\Policies\Microsoft\PassportForWork" /v Enabled
reg query "HKLM\SOFTWARE\Policies\Microsoft\PassportForWork" /v RequireSecurityDevice
reg query "HKLM\SOFTWARE\Policies\Microsoft\PassportForWork" /v UseCloudTrustForOnPremAuth
echo === Security configuration ===
reg query "HKLM\SYSTEM\CurrentControlSet\Control\Lsa" /v RunAsPPL
reg query "HKLM\SYSTEM\CurrentControlSet\Control\Lsa" /v LsaCfgFlags
reg query "HKLM\SYSTEM\CurrentControlSet\Control\DeviceGuard" /v EnableVirtualizationBasedSecurity
echo === End ===
echo Missing values or access denied are inconclusive.
) > "%OUT%" 2>&1
echo Report: "%OUT%"
endlocal
