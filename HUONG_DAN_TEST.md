# 📋 HƯỚNG DẪN TEST MASS-TRANSIT SAGA WORKFLOW

## 🚀 **CÁCH 1: Dùng Visual Studio/Rider (Dễ nhất)**

### Bước 1: Chạy Worker
Mở terminal 1 và chạy:
```bash
dotnet run --project MassTransitSample.Worker/MassTransitSample.Worker.csproj
```

### Bước 2: Chạy API
Mở terminal 2 và chạy:
```bash
dotnet run --project MassTransitSample.API/MassTransitSample.API.csproj
```

### Bước 3: Test bằng file .http
1. Mở file `MassTransitSample.API/TestOrderWorkflow.http` trong Visual Studio
2. Đảm bảo port đúng (thường là `http://localhost:5001`)
3. Click vào từng request và nhấn **Send Request** (hoặc Ctrl+Enter)
4. Thực hiện theo thứ tự:
   - Tạo đơn hàng → Copy OrderId từ response
   - Duyệt đơn → Thay `{orderId}` bằng OrderId vừa copy
   - Thanh toán → Thay `{orderId}` bằng OrderId
   - Thông báo → Thay `{orderId}` bằng OrderId

---

## 🚀 **CÁCH 2: Dùng PowerShell Script (Tự động)**

### Bước 1: Chạy Worker
```bash
dotnet run --project MassTransitSample.Worker/MassTransitSample.Worker.csproj
```

### Bước 2: Chạy API
```bash
dotnet run --project MassTransitSample.API/MassTransitSample.API.csproj
```

### Bước 3: Chạy script test
Mở PowerShell và chạy:
```powershell
.\TestWorkflow.ps1
```

Script sẽ tự động chạy tất cả các bước và hiển thị kết quả!

---

## 🚀 **CÁCH 3: Dùng cURL (Thủ công)**

### Bước 1 & 2: Chạy Worker và API như trên

### Bước 3: Test từng bước (copy và paste vào terminal)

#### Tạo đơn hàng:
```bash
curl -X POST http://localhost:5001/orders ^
  -H "Content-Type: application/json" ^
  -d "{\"orderNumber\":\"SO-1001\",\"amount\":150000}"
```

**Copy OrderId từ response** (ví dụ: `123e4567-e89b-12d3-a456-426614174000`)

#### Duyệt đơn (thay `YOUR_ORDER_ID` bằng OrderId vừa copy):
```bash
curl -X POST http://localhost:5001/orders/YOUR_ORDER_ID/approve ^
  -H "Content-Type: application/json" ^
  -d "{\"approvedBy\":\"admin\"}"
```

#### Thanh toán (thay `YOUR_ORDER_ID`):
```bash
curl -X POST http://localhost:5001/orders/YOUR_ORDER_ID/pay ^
  -H "Content-Type: application/json" ^
  -d "{\"amount\":150000,\"paymentReference\":\"PAY-123456\"}"
```

#### Thông báo (thay `YOUR_ORDER_ID`):
```bash
curl -X POST http://localhost:5001/orders/YOUR_ORDER_ID/notify ^
  -H "Content-Type: application/json" ^
  -d "{\"channel\":\"email\",\"message\":\"Đơn hàng đã thanh toán thành công!\"}"
```

#### Hủy đơn (nếu muốn test hủy):
```bash
curl -X POST http://localhost:5001/orders/YOUR_ORDER_ID/cancel ^
  -H "Content-Type: application/json" ^
  -d "{\"reason\":\"Khách hàng yêu cầu hủy\"}"
```

---

## 📊 **LUỒNG WORKFLOW**

```
1. Submit Order (Submitted)
   ↓
2. Approve Order (Approved)
   ↓
3. Complete Payment (Paid)
   ↓
4. Notify Customer (Notified) → Finalize
```

Hoặc có thể hủy bất cứ lúc nào:
```
Submit Order → Cancel Order (Cancelled) → Finalize
```

---

## ✅ **KIỂM TRA KẾT QUẢ**

1. **Kiểm tra terminal Worker**: Sẽ thấy logs về việc nhận message và chuyển trạng thái
2. **Kiểm tra RabbitMQ Management**: Vào http://localhost:15672 (guest/guest) để xem queues và messages
3. **Kiểm tra API response**: Mỗi request sẽ trả về HTTP 202 Accepted nếu thành công

---

## 🐛 **XỬ LÝ LỖI**

- **Lỗi kết nối RabbitMQ**: Đảm bảo RabbitMQ đang chạy (localhost:5672)
- **Lỗi không tìm thấy endpoint**: Kiểm tra port API (có thể là 5001, 5000, hoặc 7001)
- **Lỗi Worker không nhận message**: Đảm bảo Worker đang chạy trước khi gửi request

---

**Chúc bạn test thành công! 🎉**

