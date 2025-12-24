# ASP.NET Minimal API - Docker Example

Просто ASP.NET Minimal API приложение, демонстриращо употребата на Docker.

## Endpoints

- `GET /` - Връща "Hello World!"
- `GET /api/hello/{name}` - Връща персонализирано поздравление
- `GET /api/time` - Връща текущото време
- `POST /api/echo` - Приема JSON и го връща обратно

## Стартиране без Docker

```bash
dotnet run
```

Приложението ще е достъпно на:
- http://localhost:5000
- https://localhost:5001

## Стартиране с Docker

### Build на Docker image

```bash
docker build -t minimalapi .
```

### Стартиране на контейнер

```bash
docker run -p 8080:8080 -p 8081:8081 minimalapi
```

Приложението ще е достъпно на http://localhost:8080

### Стартиране в detached режим

```bash
docker run -d -p 8080:8080 -p 8081:8081 --name myapi minimalapi
```

### Спиране на контейнера

```bash
docker stop myapi
docker rm myapi
```

## Примерни заявки

### GET заявка с име

```bash
curl http://localhost:8080/api/hello/Atanas
```

### GET заявка за време

```bash
curl http://localhost:8080/api/time
```

### POST заявка

```bash
curl -X POST http://localhost:8080/api/echo \
  -H "Content-Type: application/json" \
  -d "{\"message\": \"Hello from Docker!\"}"
```

## Технологии

- .NET 10.0
- ASP.NET Core Minimal API
- Docker
