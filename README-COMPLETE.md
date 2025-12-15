# MicroCommerce - Kompletna In-Memory Aplikacija

## 🎉 Aplikacija je završena!

Sve servise su implementirani sa in-memory skladištem, što znači da možete pokrenuti aplikaciju bez ikakve baze podataka ili Docker-a.

## 📦 Servisi

Aplikacija se sastoji od sledećih servisa:

1. **API Gateway** (port 5000) - Frontend UI + Reverse Proxy
2. **Catalog.API** (port 5001) - Upravljanje proizvodima
3. **Basket.API** (port 5002) - Upravljanje korpom
4. **Identity.API** (port 5003) - Autentifikacija i autorizacija
5. **Order.API** (port 5004) - Upravljanje porudžbinama

## 🚀 Pokretanje

### Windows

Jednostavno pokrenite:
```bash
START.bat
```

ili PowerShell verziju:
```bash
START.ps1
```

Ovo će automatski pokrenuti sve servise i otvoriti browser sa frontend aplikacijom.

### Zaustavljanje

Pokrenite:
```bash
STOP.bat
```

ili:
```bash
STOP.ps1
```

## 🎨 Frontend UI

Moderna, responsive web aplikacija dostupna na `http://localhost:5000` sa sledećim funkcionalnostima:

- ✅ **Pregled proizvoda** sa paginacijom i filtriranjem
- ✅ **Registracija i prijava** korisnika
- ✅ **Dodavanje proizvoda u korpu**
- ✅ **Upravljanje korpom** (dodavanje, uklanjanje, ažuriranje količine)
- ✅ **Kreiranje porudžbine** sa adresom za dostavu
- ✅ **Pregled porudžbina**
- ✅ **JWT autentifikacija** - token se čuva u localStorage

## 🔑 Test Korisnici

Možete kreirati novog korisnika kroz UI ili koristiti API:

### Registracija
```bash
POST http://localhost:5000/api/auth/register
{
  "email": "test@example.com",
  "password": "Test123!",
  "firstName": "Test",
  "lastName": "User"
}
```

### Prijava
```bash
POST http://localhost:5000/api/auth/login
{
  "email": "test@example.com",
  "password": "Test123!"
}
```

## 📡 API Endpoints

### Catalog Service
- `GET /api/products` - Lista proizvoda (sa paginacijom i filtriranjem)
- `GET /api/products/{id}` - Detalji proizvoda
- `GET /api/brands` - Lista brendova
- `GET /api/producttypes` - Lista tipova proizvoda

### Basket Service (zahteva autentifikaciju)
- `GET /api/basket` - Vrati korpu korisnika
- `POST /api/basket/items` - Dodaj proizvod u korpu
- `PUT /api/basket/items` - Ažuriraj količinu proizvoda
- `DELETE /api/basket/items/{productId}` - Ukloni proizvod iz korpe
- `DELETE /api/basket` - Isprazni korpu

### Order Service (zahteva autentifikaciju)
- `GET /api/orders` - Lista porudžbina korisnika
- `GET /api/orders/{id}` - Detalji porudžbine
- `POST /api/orders` - Kreiraj novu porudžbinu iz korpe
- `GET /api/orders/all` - Lista svih porudžbina (Admin only)
- `PUT /api/orders/{id}/status` - Ažuriraj status porudžbine (Admin only)

### Identity Service
- `POST /api/auth/register` - Registracija novog korisnika
- `POST /api/auth/login` - Prijava korisnika

## 🛠️ Tehnologije

- **.NET 9** - Backend framework
- **ASP.NET Core** - Web API
- **YARP** - API Gateway / Reverse Proxy
- **JWT** - Autentifikacija
- **In-Memory Storage** - Svi podaci se čuvaju u memoriji (bez baze podataka)
- **Vanilla JavaScript** - Frontend (bez framework-a)

## 📝 Napomene

- Svi podaci se gube kada se servisi zaustave (in-memory storage)
- JWT token se čuva u browser localStorage
- Frontend je single-page aplikacija (SPA)
- Svi servisi koriste isti JWT secret key za validaciju tokena
- CORS je omogućen za sve izvore (development mode)

## 🎯 Funkcionalnosti

### ✅ Implementirano

- [x] Catalog Service sa CRUD operacijama
- [x] Identity Service sa JWT autentifikacijom
- [x] Basket Service sa in-memory skladištem
- [x] Order Service sa kreiranjem porudžbina
- [x] API Gateway sa rutiranjem
- [x] Modern frontend UI
- [x] Paginacija proizvoda
- [x] Filtriranje proizvoda po brendu i tipu
- [x] Upravljanje korpom
- [x] Kreiranje porudžbina
- [x] Pregled porudžbina
- [x] Responsive dizajn

## 🐛 Troubleshooting

### Servisi se ne pokreću
- Proverite da li su portovi 5000-5004 slobodni
- Proverite da li imate .NET 9 SDK instaliran
- Pokrenite `dotnet restore` u root direktorijumu

### Frontend ne radi
- Proverite da li je API Gateway pokrenut na portu 5000
- Proverite browser konzolu za greške
- Proverite da li su svi servisi pokrenuti

### Autentifikacija ne radi
- Proverite da li je token validan u localStorage
- Proverite da li su Identity i ostali servisi pokrenuti
- Proverite da li su JWT konfiguracije iste u svim servisima

## 📚 Dodatne informacije

Za više detalja o arhitekturi, pogledajte glavni `README.md` fajl.

