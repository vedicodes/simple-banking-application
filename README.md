# BenchBank

Simple microservices demo with an API Gateway.

## Services

- **ApiGateway** (Ocelot + Eureka) — http://localhost:5074
- **CustomerManagement**
- **AccountManagement**
- **Eureka** — http://localhost:8761

## Endpoint Requests

- `Bench Bank.postman_collection.json`
- `ApiGateway.http`

## Run

```bash
docker compose up -d --build