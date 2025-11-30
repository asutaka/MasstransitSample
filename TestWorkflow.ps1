# PowerShell Script để test MassTransit Saga Workflow
# Chạy: .\TestWorkflow.ps1

$apiUrl = "http://localhost:5085"
$contentType = "application/json"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "MassTransit Saga Workflow Test" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Đảm bảo Worker và API đang chạy!" -ForegroundColor Yellow
Write-Host ""

# Bước 1: Tạo đơn hàng
Write-Host "[1/4] Tạo đơn hàng mới..." -ForegroundColor Green
$orderBody = @{
    orderNumber = "SO-TEST-$(Get-Date -Format 'yyyyMMddHHmmss')"
    amount = 150000
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$apiUrl/orders" -Method POST -Body $orderBody -ContentType $contentType
    $orderId = $response.orderId
    Write-Host "✓ Đơn hàng đã được tạo! OrderId: $orderId" -ForegroundColor Green
    Write-Host ""
    
    # Bước 2: Duyệt đơn
    Write-Host "[2/4] Duyệt đơn hàng..." -ForegroundColor Green
    Start-Sleep -Seconds 2
    $approveBody = @{
        approvedBy = "admin"
    } | ConvertTo-Json
    
    Invoke-RestMethod -Uri "$apiUrl/orders/$orderId/approve" -Method POST -Body $approveBody -ContentType $contentType | Out-Null
    Write-Host "✓ Đơn hàng đã được duyệt!" -ForegroundColor Green
    Write-Host ""
    
    # Bước 3: Thanh toán
    Write-Host "[3/4] Thanh toán đơn hàng..." -ForegroundColor Green
    Start-Sleep -Seconds 2
    $paymentBody = @{
        amount = 150000
        paymentReference = "PAY-$(Get-Random -Minimum 100000 -Maximum 999999)"
    } | ConvertTo-Json
    
    Invoke-RestMethod -Uri "$apiUrl/orders/$orderId/pay" -Method POST -Body $paymentBody -ContentType $contentType | Out-Null
    Write-Host "✓ Đơn hàng đã được thanh toán!" -ForegroundColor Green
    Write-Host ""
    
    # Bước 4: Thông báo
    Write-Host "[4/4] Gửi thông báo cho khách hàng..." -ForegroundColor Green
    Start-Sleep -Seconds 2
    $notifyBody = @{
        channel = "email"
        message = "Đơn hàng của bạn đã được thanh toán thành công!"
    } | ConvertTo-Json
    
    Invoke-RestMethod -Uri "$apiUrl/orders/$orderId/notify" -Method POST -Body $notifyBody -ContentType $contentType | Out-Null
    Write-Host "✓ Đã gửi thông báo!" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "✓ TẤT CẢ CÁC BƯỚC HOÀN TẤT!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "Kiểm tra terminal Worker để xem logs của Saga" -ForegroundColor Yellow
    Write-Host "OrderId: $orderId" -ForegroundColor Cyan
    
} catch {
    Write-Host "✗ Lỗi: $_" -ForegroundColor Red
    Write-Host "Đảm bảo API đang chạy tại $apiUrl" -ForegroundColor Yellow
}

