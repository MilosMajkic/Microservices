# Postman Guide - Kako testirati API

## Problem sa 415 Unsupported Media Type

Ako dobijaš **415 Unsupported Media Type** grešku, proveri sledeće:

## ✅ Podešavanja u Postman-u

### 1. Postavi pravi Content-Type header

1. U Postman-u, otvori zahtev
2. Idi na **Headers** tab
3. Dodaj header:
   - **Key**: `Content-Type`
   - **Value**: `application/json`

### 2. Postavi Body format

1. Idi na **Body** tab
2. Izaberi **raw**
3. U dropdown-u desno od "raw", izaberi **JSON** (ne Text!)

### 3. Primer JSON body za Register:

```json
{
  "email": "test@example.com",
  "password": "Test123!",
  "firstName": "Test",
  "lastName": "User"
}
```

### 4. Primer JSON body za Login:

```json
{
  "email": "test@example.com",
  "password": "Test123!"
}
```

## 📋 Kompletni Primer za Register

**Method**: `POST`  
**URL**: `http://localhost:5003/api/auth/register`

**Headers**:
```
Content-Type: application/json
```

**Body** (raw, JSON):
```json
{
  "email": "test@example.com",
  "password": "Test123!",
  "firstName": "Test",
  "lastName": "User"
}
```

## 📋 Kompletni Primer za Login

**Method**: `POST`  
**URL**: `http://localhost:5003/api/auth/login`

**Headers**:
```
Content-Type: application/json
```

**Body** (raw, JSON):
```json
{
  "email": "test@example.com",
  "password": "Test123!"
}
```

## ✅ Očekivani Response

Uspešan response će izgledati ovako:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": "12345678-1234-1234-1234-123456789012",
  "email": "test@example.com",
  "firstName": "Test",
  "lastName": "User",
  "roles": ["User"]
}
```

## ⚠️ Česti Problemi

1. **415 Error**: Nisi postavio `Content-Type: application/json` header
2. **400 Error**: JSON format nije validan ili nedostaju obavezna polja
3. **500 Error**: Server greška - proveri da li je servis pokrenut

## 🔍 Provera

Ako i dalje imaš probleme:
1. Proveri da li je Identity.API servis pokrenut na portu 5003
2. Proveri da li si izabrao **JSON** format u Body tabu (ne Text!)
3. Proveri da li imaš `Content-Type: application/json` u Headers tabu

