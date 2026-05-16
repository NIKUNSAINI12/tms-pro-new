# TMS App Testing Helper
# This script sets up port forwarding and keeps the Metro bundler ready.

echo "--- 0. Checking for Connected Phone ---"
$devices = adb devices | Select-String -Pattern "\tdevice$"
if (-not $devices) {
    echo "ERROR: No phone detected! Please connect your phone via USB or ADB Wireless."
    echo "If using wireless ADB, run: adb connect <your_phone_ip>"
    exit
}
echo "Phone detected: $($devices[0])"

echo ""
echo "--- 1. Cleaning up Port 8081 ---"
$portTask = netstat -ano | findstr :8081
if ($portTask) {
    echo "Found existing process on 8081. Killing it..."
    $pidToKill = ($portTask[0].Trim() -split '\s+')[-1]
    taskkill /F /PID $pidToKill
} else {
    echo "Port 8081 is clear."
}

echo ""
echo "--- 2. Setting up Port Forwarding (ADB Reverse) ---"
adb reverse tcp:8081 tcp:8081
adb reverse tcp:5128 tcp:5128
echo "DONE: Port forwarding set. Local IP: 172.16.16.123"

echo ""
echo "--- 3. Starting Metro Bundler ---"
echo "IF YOU SEE THE ERROR ON YOUR PHONE:"
echo "1. Shake the phone to open Dev Menu."
echo "2. Go to 'Settings' -> 'Debug server host & port'."
echo "3. Type this exactly: 172.16.16.123:8081"
echo "4. Go back and tap 'Reload'."
echo ""
echo "CRITICAL: If your phone disconnects, just re-run this script (.\setup_testing.ps1)."
npm start
