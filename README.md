# myclawcode

这是 `myclawcode` 仓库的初始版本，基于 **ASP.NET Core Web API (.NET 8)**。

## 当前内容

- ASP.NET Core Web API 项目骨架
- Swagger
- 根路由 `GET /`
- 健康检查接口 `GET /health`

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

## 当前定位

这是一个 **正式仓库初始化版本**，目标是为后续功能开发提供可持续的基础工程骨架。

## 推荐后续演进结构

后续可逐步演进为：
- `Controllers/`
- `Application/`
- `Domain/`
- `Infrastructure/`
- `Contracts/`

## 后续建议

- 增加 Controllers / Application / Infrastructure 等分层结构
- 引入配置管理与环境区分
- 增加日志、异常处理、中间件
- 增加具体业务模块（如订单、用户、支付等）
