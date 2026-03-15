# myclawcode

这是 `myclawcode` 仓库的 ASP.NET Core Web API 项目，当前已包含基础订单 API 模块。

## 当前能力

- Swagger
- `GET /`
- `GET /health`
- `GET /api/orders`
- `GET /api/orders/{id}`
- `POST /api/orders`
- `PUT /api/orders/{id}/status`

## 本地运行

```bash
dotnet restore
dotnet build
dotnet run
```

默认启动后可访问（按当前 launchSettings.json）：
- Swagger: `http://localhost:5031/swagger`
- Root: `http://localhost:5031/`
- Health: `http://localhost:5031/health`

## 订单 API 示例

### 创建订单
```bash
curl -X POST http://localhost:5031/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "U1001",
    "amount": 199.00
  }'
```

### 查询订单列表
```bash
curl "http://localhost:5031/api/orders?userId=U1001&status=Created"
```

### 更新订单状态
```bash
curl -X PUT http://localhost:5031/api/orders/ORD123/status \
  -H "Content-Type: application/json" \
  -d '{
    "status": "Paid"
  }'
```

## 当前实现说明

- 使用 SQLite + EF Core 持久化订单数据
- 支持最小状态流转：
  - `Created -> Paid / Cancelled`
  - `Paid -> Completed / Cancelled`
  - `Cancelled` / `Completed` 为终态
- 列表接口支持基础查询参数：`userId`、`status`

## 当前限制

- 未接入鉴权
- 未包含商品明细与复杂状态流转
- 未引入完整分层架构，仅保留最小可维护结构

## 推荐后续演进结构

后续可逐步演进为：
- `Controllers/`
- `Application/`
- `Domain/`
- `Infrastructure/`
- `Contracts/`
