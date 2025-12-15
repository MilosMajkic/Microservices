# Mikroservisni E-Commerce Sistem - In-Memory Verzija

Ova verzija projekta **ne zahteva bazu podataka** - sve radi u memoriji. Idealno za brzo testiranje bez Docker-a!

## 🎯 Razlike od Originalne Verzije

- **Catalog.API**: Koristi `InMemoryCatalogService` umesto SQL Server baze
- **Identity.API**: Koristi `InMemoryDatabase` umesto SQL Server baze
- **Nema potrebe za Docker Compose** - možeš pokrenuti direktno!

## 🚀 Pokretanje (Bez Docker-a)

### 1. Pokreni Catalog Service

```bash
cd src/Services/Catalog.API
dotnet run
```

Dostupan na: `http://localhost:5001`

### 2. Pokreni Identity Service

```bash
cd src/Services/Identity.API
dotnet run
```

Dostupan na: `http://localhost:5003`

### 3. Pokreni API Gateway

```bash
cd src/Gateways/ApiGateway
dotnet run
```

Dostupan na: `http://localhost:5000`

## 📝 Napomene

- **Podaci se gube pri restartu** - ovo je in-memory verzija, podaci se ne čuvaju trajno
- **Seed podaci**: Catalog servis ima 3 proizvoda, 3 brenda i 3 tipa proizvoda unapred
- **Identity**: Korisnici se čuvaju u memoriji, ali se gube pri restartu

## 🧪 Testiranje

### Testiranje kroz Gateway:

```bash
# Lista proizvoda
curl http://localhost:5000/api/products

# Registracija korisnika
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test123!",
    "firstName": "Test",
    "lastName": "User"
  }'

# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test123!"
  }'
```

## ⚠️ Važno

Ova verzija je **samo za testiranje**. Za produkciju koristi originalnu verziju sa SQL Server bazama.

