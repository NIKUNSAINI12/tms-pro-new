$loginBody = @{
    CompanyCode = 'C001'
    UserName = 'Admin'
    Password = '123456'
} | ConvertTo-Json

$loginRes = Invoke-RestMethod -Uri 'https://RKVapi.empowerlogics.com/api/v1/User/Login' -Method Post -Body $loginBody -ContentType 'application/json'

Write-Host "--- LOGIN RESPONSE ---"
$loginRes | ConvertTo-Json -Depth 5
