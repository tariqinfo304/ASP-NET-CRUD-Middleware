# API Testing Guide - UserApi CRUD

Complete guide for testing the UserApi endpoints using various methods.

## 📋 Table of Contents

- [Swagger UI Testing](#swagger-ui-testing)
- [cURL Commands](#curl-commands)
- [PowerShell Commands](#powershell-commands)
- [Postman Collection](#postman-collection)
- [HTTP File Testing](#http-file-testing)
- [Response Codes](#response-codes)

---

## 🎨 Swagger UI Testing

### Access Swagger UI

1. Start the application:
   ```bash
   dotnet run
   ```

2. Open browser and navigate to:
   ```
   https://localhost:7148/swagger
   ```

3. You'll see an interactive API documentation with all endpoints

### Using Swagger UI

1. **Expand an endpoint** by clicking on it
2. **Click "Try it out"** button
3. **Enter request data** in the provided fields
4. **Click "Execute"** to send the request
5. **View response** below (status code, body, headers)

---

## 🌐 cURL Commands

### Users API

#### Get All Users
```bash
curl -X GET "https://localhost:7148/api/users" -H "accept: application/json"
```

#### Get User by ID
```bash
curl -X GET "https://localhost:7148/api/users/1" -H "accept: application/json"
```

#### Create New User
```bash
curl -X POST "https://localhost:7148/api/users" \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john.doe@example.com",
    "phone": "+1234567890"
  }'
```

#### Update User
```bash
curl -X PUT "https://localhost:7148/api/users/1" \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "John Updated",
    "email": "john.updated@example.com",
    "phone": "+1234567890"
  }'
```

#### Delete User
```bash
curl -X DELETE "https://localhost:7148/api/users/1" \
  -H "accept: application/json"
```

---

### Products API

#### Get All Products
```bash
curl -X GET "https://localhost:7148/api/products" -H "accept: application/json"
```

#### Get Product by ID
```bash
curl -X GET "https://localhost:7148/api/products/1" -H "accept: application/json"
```

#### Create New Product
```bash
curl -X POST "https://localhost:7148/api/products" \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop",
    "description": "High-performance laptop for developers",
    "price": 1299.99,
    "stock": 50
  }'
```

#### Update Product
```bash
curl -X PUT "https://localhost:7148/api/products/1" \
  -H "accept: application/json" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "Gaming Laptop",
    "description": "High-performance gaming laptop",
    "price": 1599.99,
    "stock": 30
  }'
```

#### Delete Product
```bash
curl -X DELETE "https://localhost:7148/api/products/1" \
  -H "accept: application/json"
```

---

## 💻 PowerShell Commands

### Users API

#### Get All Users
```powershell
Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Get
```

#### Get User by ID
```powershell
Invoke-RestMethod -Uri "https://localhost:7148/api/users/1" -Method Get
```

#### Create New User
```powershell
$headers = @{
    "Content-Type" = "application/json"
}

$body = @{
    name = "Jane Smith"
    email = "jane.smith@example.com"
    phone = "+1987654321"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Post -Headers $headers -Body $body
```

#### Update User
```powershell
$headers = @{
    "Content-Type" = "application/json"
}

$body = @{
    id = 1
    name = "Jane Updated"
    email = "jane.updated@example.com"
    phone = "+1987654321"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7148/api/users/1" -Method Put -Headers $headers -Body $body
```

#### Delete User
```powershell
Invoke-RestMethod -Uri "https://localhost:7148/api/users/1" -Method Delete
```

---

### Products API

#### Get All Products
```powershell
Invoke-RestMethod -Uri "https://localhost:7148/api/products" -Method Get
```

#### Create New Product
```powershell
$headers = @{
    "Content-Type" = "application/json"
}

$body = @{
    name = "Wireless Mouse"
    description = "Ergonomic wireless mouse"
    price = 29.99
    stock = 150
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7148/api/products" -Method Post -Headers $headers -Body $body
```

#### Update Product
```powershell
$headers = @{
    "Content-Type" = "application/json"
}

$body = @{
    id = 1
    name = "Gaming Mouse"
    description = "RGB gaming mouse with 16000 DPI"
    price = 79.99
    stock = 100
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7148/api/products/1" -Method Put -Headers $headers -Body $body
```

---

## 📮 Postman Collection

### Setting Up Postman

1. **Create a new Collection** named "UserApi"
2. **Add environment variable:**
   - Variable: `baseUrl`
   - Value: `https://localhost:7148`

### Request Examples

#### 1. Get All Users
- **Method:** GET
- **URL:** `{{baseUrl}}/api/users`
- **Headers:** None required

#### 2. Create User
- **Method:** POST
- **URL:** `{{baseUrl}}/api/users`
- **Headers:** 
  - `Content-Type: application/json`
- **Body (raw JSON):**
  ```json
  {
    "name": "Alice Johnson",
    "email": "alice@example.com",
    "phone": "+1555123456"
  }
  ```

#### 3. Update User
- **Method:** PUT
- **URL:** `{{baseUrl}}/api/users/1`
- **Headers:**
  - `Content-Type: application/json`
- **Body (raw JSON):**
  ```json
  {
    "id": 1,
    "name": "Alice Updated",
    "email": "alice.updated@example.com",
    "phone": "+1555123456"
  }
  ```

#### 4. Get Product by ID with Tests
- **Method:** GET
- **URL:** `{{baseUrl}}/api/products/1`
- **Tests (JavaScript):**
  ```javascript
  pm.test("Status code is 200", function () {
      pm.response.to.have.status(200);
  });
  
  pm.test("Product has required fields", function () {
      var jsonData = pm.response.json();
      pm.expect(jsonData).to.have.property('id');
      pm.expect(jsonData).to.have.property('name');
      pm.expect(jsonData).to.have.property('price');
  });
  ```

---

## 📄 HTTP File Testing

### Using UserApi.http

If you're using **Visual Studio 2022** or **VS Code with REST Client extension**, you can use the HTTP file.

Create or update `UserApi.http`:

```http
@baseUrl = https://localhost:7148

### Get All Users
GET {{baseUrl}}/api/users
Accept: application/json

### Get User by ID
GET {{baseUrl}}/api/users/1
Accept: application/json

### Create New User
POST {{baseUrl}}/api/users
Content-Type: application/json

{
  "name": "Bob Wilson",
  "email": "bob.wilson@example.com",
  "phone": "+1555987654"
}

### Update User
PUT {{baseUrl}}/api/users/1
Content-Type: application/json

{
  "id": 1,
  "name": "Bob Updated",
  "email": "bob.updated@example.com",
  "phone": "+1555987654"
}

### Delete User
DELETE {{baseUrl}}/api/users/1

### ==========================================
### Products API
### ==========================================

### Get All Products
GET {{baseUrl}}/api/products
Accept: application/json

### Get Product by ID
GET {{baseUrl}}/api/products/1
Accept: application/json

### Create New Product
POST {{baseUrl}}/api/products
Content-Type: application/json

{
  "name": "Mechanical Keyboard",
  "description": "RGB mechanical gaming keyboard",
  "price": 149.99,
  "stock": 75
}

### Update Product
PUT {{baseUrl}}/api/products/1
Content-Type: application/json

{
  "id": 1,
  "name": "Premium Mechanical Keyboard",
  "description": "RGB mechanical gaming keyboard with Cherry MX switches",
  "price": 199.99,
  "stock": 50
}

### Delete Product
DELETE {{baseUrl}}/api/products/1
```

**How to Use:**
1. Open `UserApi.http` in VS Code or Visual Studio
2. Click "Send Request" link above each request
3. View response in separate panel

---

## 📊 Response Codes

### Success Responses

| Code | Description | When |
|------|-------------|------|
| `200 OK` | Success | GET requests returning data |
| `201 Created` | Resource created | POST requests successful |
| `204 No Content` | Success, no content | PUT/DELETE successful |

### Client Error Responses

| Code | Description | When |
|------|-------------|------|
| `400 Bad Request` | Invalid request | Validation failed, ID mismatch |
| `404 Not Found` | Resource not found | GET/PUT/DELETE with invalid ID |

### Server Error Responses

| Code | Description | When |
|------|-------------|------|
| `500 Internal Server Error` | Server error | Unhandled exceptions |

---

## 🧪 Testing Scenarios

### Scenario 1: Complete User CRUD Flow

```powershell
# 1. Get all users (should be empty initially)
Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Get

# 2. Create a new user
$newUser = @{
    name = "Test User"
    email = "test@example.com"
    phone = "+1234567890"
} | ConvertTo-Json

$createdUser = Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Post `
    -Headers @{"Content-Type"="application/json"} -Body $newUser

Write-Host "Created User ID: $($createdUser.id)"

# 3. Get the created user
$userId = $createdUser.id
Invoke-RestMethod -Uri "https://localhost:7148/api/users/$userId" -Method Get

# 4. Update the user
$updateUser = @{
    id = $userId
    name = "Updated Test User"
    email = "updated@example.com"
    phone = "+1234567890"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7148/api/users/$userId" -Method Put `
    -Headers @{"Content-Type"="application/json"} -Body $updateUser

# 5. Verify update
Invoke-RestMethod -Uri "https://localhost:7148/api/users/$userId" -Method Get

# 6. Delete the user
Invoke-RestMethod -Uri "https://localhost:7148/api/users/$userId" -Method Delete

# 7. Verify deletion (should return 404)
try {
    Invoke-RestMethod -Uri "https://localhost:7148/api/users/$userId" -Method Get
} catch {
    Write-Host "User deleted successfully (404 received)"
}
```

### Scenario 2: Testing Validation

```powershell
# Test creating user without required fields
$invalidUser = @{
    phone = "+1234567890"
} | ConvertTo-Json

try {
    Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Post `
        -Headers @{"Content-Type"="application/json"} -Body $invalidUser
} catch {
    Write-Host "Validation error caught (expected)"
    Write-Host $_.Exception.Message
}
```

### Scenario 3: Testing with Invalid Data

```bash
# Try to get non-existent user
curl -X GET "https://localhost:7148/api/users/9999"
# Expected: 404 Not Found

# Try to update with ID mismatch
curl -X PUT "https://localhost:7148/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{"id": 2, "name": "Test", "email": "test@test.com"}'
# Expected: 400 Bad Request
```

---

## 🔍 Request Logging

The API includes custom middleware that logs:
- Incoming requests (method and path)
- Response status codes
- Request duration in milliseconds

**Example Console Output:**
```
➡️  Incoming Request: GET /api/users
⬅️  Response: 200 (45 ms)

➡️  Incoming Request: POST /api/users
⬅️  Response: 201 (123 ms)

➡️  Incoming Request: DELETE /api/users/1
⬅️  Response: 204 (67 ms)
```

---

## 🎯 Sample Data Sets

### Sample Users
```json
[
  {
    "name": "John Doe",
    "email": "john.doe@example.com",
    "phone": "+1234567890"
  },
  {
    "name": "Jane Smith",
    "email": "jane.smith@example.com",
    "phone": "+1987654321"
  },
  {
    "name": "Alice Johnson",
    "email": "alice.j@example.com",
    "phone": "+1555123456"
  }
]
```

### Sample Products
```json
[
  {
    "name": "Laptop",
    "description": "High-performance laptop",
    "price": 1299.99,
    "stock": 50
  },
  {
    "name": "Wireless Mouse",
    "description": "Ergonomic wireless mouse",
    "price": 29.99,
    "stock": 150
  },
  {
    "name": "Mechanical Keyboard",
    "description": "RGB gaming keyboard",
    "price": 149.99,
    "stock": 75
  },
  {
    "name": "Monitor",
    "description": "27-inch 4K monitor",
    "price": 499.99,
    "stock": 30
  }
]
```

---

## 🔧 Troubleshooting Testing Issues

### Issue: SSL Certificate Error

**cURL Solution:**
```bash
curl -k -X GET "https://localhost:7148/api/users"
```

**PowerShell Solution:**
```powershell
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
Invoke-RestMethod -Uri "https://localhost:7148/api/users" -Method Get
```

### Issue: Connection Refused

**Check if application is running:**
```bash
dotnet run
```

**Verify the port:**
Check `Properties/launchSettings.json` for the correct port number.

### Issue: 404 on All Endpoints

**Verify base URL:**
- Ensure you're using the correct protocol (https/http)
- Check the port number
- Verify the route (should include `/api/`)

---

## 📚 Additional Testing Tools

- **[Bruno](https://www.usebruno.com/)** - Open-source API client
- **[Insomnia](https://insomnia.rest/)** - REST API client
- **[HTTPie](https://httpie.io/)** - User-friendly command-line HTTP client
- **[REST Client VS Code Extension](https://marketplace.visualstudio.com/items?itemName=humao.rest-client)**

---

**Happy Testing! 🧪**

