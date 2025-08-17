
# Microservicios .net Core 9
# Patrones de deseño DDD/Clean 
# Aquitectura Hexagonal 
# SQL Server 
# RabbitMQ

- Solución: **microservicios.sln**
- Mensajería: **RabbitMQ** (publisher simple con `RabbitMQ.Client`)
- Exportación de reportes: **JSON, CSV, XLSX (ClosedXML), PDF (QuestPDF)**

## Levantar entorno
```bash
docker compose -f docker-compose.yml up -d --build
# Swagger:
#  Clientes -> http://localhost:8081/swagger
#  Cuentas  -> http://localhost:8082/swagger
# RabbitMQ Management -> http://localhost:15672 (guest/guest)
```
