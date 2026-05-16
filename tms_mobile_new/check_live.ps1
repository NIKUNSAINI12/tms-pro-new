$loginBody = @{
    CompanyCode = 'C001'
    UserName = 'Admin'
    Password = '123456'
} | ConvertTo-Json

$loginRes = Invoke-RestMethod -Uri 'https://RKVapi.empowerlogics.com/api/v1/User/Login' -Method Post -Body $loginBody -ContentType 'application/json'

if ($loginRes.isSuccess) {
    # UserId 1 for Admin
    $otpBody = @{
        UserId = 1
        Otp = $loginRes.data.otp
    } | ConvertTo-Json

    $otpRes = Invoke-RestMethod -Uri 'https://RKVapi.empowerlogics.com/api/v1/User/VerifyOtp' -Method Post -Body $otpBody -ContentType 'application/json'

    if ($otpRes.isSuccess) {
        $token = $otpRes.data.accessToken
        $headers = @{ Authorization = "Bearer $token" }
        
        Write-Host "--- FETCHING TRACKING (HSR-00001) ---"
        $statusRes = Invoke-RestMethod -Uri 'https://RKVapi.empowerlogics.com/api/v1/TmsReactApp/docket-status/HSR-00001' -Method Get -Headers $headers
        $statusRes | ConvertTo-Json -Depth 5
        
        Write-Host "--- FETCHING DELIVERIES FIRST PAGE ---"
        $deliveriesRes = Invoke-RestMethod -Uri 'https://RKVapi.empowerlogics.com/api/v1/TmsReactApp/deliveries' -Method Get -Headers $headers
        $deliveriesRes | ConvertTo-Json -Depth 5
    } else {
        Write-Host "OTP Fail: $($otpRes.message)"
    }
} else {
    Write-Host "Login Fail: $($loginRes.message)"
}
