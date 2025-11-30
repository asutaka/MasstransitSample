# Docker Deployment Guide - MassTransit Sample

Hướng dẫn deploy tất cả các service lên Docker trên Windows với cùng một domain sử dụng Nginx reverse proxy.

## 📋 Yêu cầu

- Docker Desktop for Windows (đã cài đặt và đang chạy)
- Docker Compose
- Port 80, 5672, 15672 available

## 🏗️ Kiến trúc

```
┌─────────────────────────────────────────────────────────┐
│                    Nginx (Port 80)                      │
│              http://localhost/api/*                     │
└────────────────────┬────────────────────────────────────┘
                     │
        ┌────────────┼────────────┐
        │            │            │
   ┌────▼───┐   ┌───▼────┐   ┌───▼──────┐
   │  API   │   │ Worker │   │  Email   │
   │ :5000  │◄─►│ :5002  │   │ Service  │
   └────┬───┘   └───┬────┘   └────┬─────┘
        │           │             │
        └───────────┼─────────────┘
                    │
            ┌───────▼────────┐
            │   RabbitMQ     │
            │ :5672 / :15672 │
            └────────────────┘
```

## 🚀 Cách sử dụng

### 1. Build tất cả Docker images

```powershell
cd c:\Users\asutaka\Desktop\folder
docker-compose build
```

Lệnh này sẽ build 4 images:
- `masstransit-api` - API service
- `masstransit-worker` - Worker service (gRPC + Saga)
- `masstransit-emailservice` - Email background service
- `masstransit-nginx` - Nginx reverse proxy

### 2. Start tất cả services

```powershell
docker-compose up -d
```

Flag `-d` để chạy ở background (detached mode).

### 3. Kiểm tra trạng thái services

```powershell
docker-compose ps
```

Tất cả services phải có status `Up` và healthy.

### 4. Xem logs

```powershell
# Xem logs của tất cả services
docker-compose logs -f

# Xem logs của một service cụ thể
docker-compose logs -f api
docker-compose logs -f worker
docker-compose logs -f emailservice
docker-compose logs -f rabbitmq
```

## 🧪 Test API

### Health Check

```powershell
curl http://localhost/health
```

Kết quả: `healthy`

### Submit Order

```powershell
curl -X POST http://localhost/api/orders `
  -H "Content-Type: application/json" `
  -d '{\"orderNumber\":\"ORD-001\",\"amount\":100.50}'
```

Kết quả sẽ trả về `orderId`.

### Get Order (Test gRPC)

```powershell
curl http://localhost/api/orders/{orderId}
```

Thay `{orderId}` bằng ID nhận được từ bước trước.

### Approve Order

```powershell
curl -X POST http://localhost/api/orders/{orderId}/approve `
  -H "Content-Type: application/json" `
  -d '{\"approvedBy\":\"admin\"}'
```

### Complete Payment

```powershell
curl -X POST http://localhost/api/orders/{orderId}/pay `
  -H "Content-Type: application/json" `
  -d '{\"amount\":100.50,\"paymentReference\":\"PAY-001\"}'
```

### Cancel Order

```powershell
curl -X POST http://localhost/api/orders/{orderId}/cancel `
  -H "Content-Type: application/json" `
  -d '{\"reason\":\"Customer request\"}'
```

## 🐰 RabbitMQ Management

Truy cập RabbitMQ Management UI:

```
http://localhost:15672
Username: guest
Password: guest
```

Tại đây bạn có thể:
- Xem queues và exchanges
- Monitor message flow
- Kiểm tra connections từ các services

## 🔧 Quản lý Services

### Stop tất cả services

```powershell
docker-compose down
```

### Stop và xóa volumes (reset data)

```powershell
docker-compose down -v
```

### Restart một service cụ thể

```powershell
docker-compose restart api
docker-compose restart worker
```

### Rebuild và restart

```powershell
docker-compose up -d --build
```

### Scale một service (nếu cần)

```powershell
# Chạy 3 instances của worker
docker-compose up -d --scale worker=3
```

## 📊 Monitoring

### Xem resource usage

```powershell
docker stats
```

### Xem logs real-time

```powershell
docker-compose logs -f --tail=100
```

## 🐛 Troubleshooting

### Service không start được

1. Kiểm tra logs:
   ```powershell
   docker-compose logs [service-name]
   ```

2. Kiểm tra port conflicts:
   ```powershell
   netstat -ano | findstr :80
   netstat -ano | findstr :5672
   netstat -ano | findstr :15672
   ```

### RabbitMQ connection failed

1. Đảm bảo RabbitMQ container đã healthy:
   ```powershell
   docker-compose ps rabbitmq
   ```

2. Kiểm tra RabbitMQ logs:
   ```powershell
   docker-compose logs rabbitmq
   ```

### gRPC communication failed

1. Kiểm tra Worker service đang chạy:
   ```powershell
   docker-compose ps worker
   ```

2. Kiểm tra network connectivity:
   ```powershell
   docker-compose exec api ping worker
   ```

### Rebuild từ đầu

```powershell
# Stop và xóa tất cả
docker-compose down -v

# Xóa images cũ
docker rmi masstransit-api masstransit-worker masstransit-emailservice masstransit-nginx

# Build lại
docker-compose build --no-cache

# Start lại
docker-compose up -d
```

## 🌐 Truy cập Services

| Service | URL | Mô tả |
|---------|-----|-------|
| API (qua Nginx) | http://localhost/api/* | REST API endpoints |
| RabbitMQ Management | http://localhost:15672 | RabbitMQ admin UI |
| Health Check | http://localhost/health | Nginx health check |

## 📝 Lưu ý

- Tất cả services giao tiếp qua Docker network `masstransit-network`
- RabbitMQ data được lưu trong volume `rabbitmq_data` (persistent)
- Saga state hiện tại dùng InMemory (sẽ mất khi restart Worker)
- Configuration cho Docker environment nằm trong `appsettings.Docker.json`

## 🔐 Production Deployment

Nếu deploy lên production, cần:

1. **Thêm SSL/TLS**
   - Cấu hình HTTPS trong Nginx
   - Sử dụng Let's Encrypt hoặc SSL certificates

2. **Secrets Management**
   - Không hardcode credentials
   - Sử dụng Docker secrets hoặc environment variables từ secure store

3. **Persistent Storage cho Saga**
   - Thay InMemoryRepository bằng SQL Server hoặc PostgreSQL
   - Cấu hình connection string qua environment variables

4. **Monitoring & Logging**
   - Thêm Application Insights hoặc ELK stack
   - Centralized logging

5. **Health Checks**
   - Implement proper health check endpoints
   - Configure Docker healthcheck cho tất cả services

## 📚 Tài liệu tham khảo

- [Docker Compose Documentation](https://docs.docker.com/compose/)
- [MassTransit Documentation](https://masstransit.io/)
- [Nginx Reverse Proxy Guide](https://docs.nginx.com/nginx/admin-guide/web-server/reverse-proxy/)
