# E-Commerce Microservices System

This is a complete .NET microservices architecture for an e-commerce platform with event-driven communication using NATS messaging and PostgreSQL databases.

## Architecture Overview

### System Actors

1. **Admin**
   - Manages products, categories, orders, customers, and promotions
   - Full access to all system data and features

2. **Customer**
   - Browse products
   - Add products to cart
   - Place orders
   - Limited to purchase-related features

### Microservices

1. **Commerce Service** (Port 5001)
   - Core service handling all e-commerce business processes
   - Manages: Products, Categories, Customers, Orders
   - Event Producer: Publishes `order.created` events
   - Event Consumer: Subscribes to `order.created` for local logging

2. **Notification Service** (Port 5002)
   - Manages in-app notifications
   - Sends payment and order status notifications
   - Event Consumer: Subscribes to `order.created` events
   - Stores notifications in database

3. **Payment Service** (Port 5003)
   - Creates payment bills
   - Manages transactions and payment status
   - Event Consumer: Subscribes to `order.created` events
   - Stores payment records in database

4. **NATS Server** (Port 4222)
   - Message broker for asynchronous communication
   - JetStream enabled for persistent messaging
   - Monitoring available on port 8222

5. **PostgreSQL** (Port 5432)
   - Database for all services (database-per-service pattern)
   - Three separate databases: commerce_db, notification_db, payment_db

## Technologies

- .NET 8.0
- NATS.Client (1.1.8)
- Npgsql.EntityFrameworkCore.PostgreSQL (8.0.11)
- Docker & Docker Compose
- Swagger/OpenAPI

## Database Schema

### Commerce Service (commerce_db)

**Categories**
- Id (UUID, PK)
- Name (VARCHAR 100)
- Description (VARCHAR 500)
- CreatedAt (TIMESTAMP)
- UpdatedAt (TIMESTAMP)
- IsActive (BOOLEAN)

**Products**
- Id (UUID, PK)
- Name (VARCHAR 200)
- Price (DECIMAL 18,2)
- Stock (INTEGER)
- Description (VARCHAR 1000)
- CategoryId (UUID, FK)
- CreatedAt (TIMESTAMP)
- UpdatedAt (TIMESTAMP)
- IsActive (BOOLEAN)

**Customers**
- Id (UUID, PK)
- Name (VARCHAR 200)
- Email (VARCHAR 200)
- Phone (VARCHAR 20)
- Address (VARCHAR 500)
- CreatedAt (TIMESTAMP)
- UpdatedAt (TIMESTAMP)
- IsActive (BOOLEAN)

**Orders**
- Id (UUID, PK)
- CustomerId (UUID, FK)
- TotalAmount (DECIMAL 18,2)
- Status (VARCHAR 50) - pending, processing, completed, cancelled
- CreatedAt (TIMESTAMP)
- UpdatedAt (TIMESTAMP)
- CompletedAt (TIMESTAMP)

**OrderItems**
- Id (UUID, PK)
- OrderId (UUID, FK)
- ProductId (UUID, FK)
- Quantity (INTEGER)
- UnitPrice (DECIMAL 18,2)
- Subtotal (DECIMAL 18,2)

### Notification Service (notification_db)

**Notifications**
- Id (UUID, PK)
- OrderId (UUID)
- CustomerId (UUID)
- Type (VARCHAR 50) - payment_pending, payment_success, etc.
- Message (VARCHAR 1000)
- CreatedAt (TIMESTAMP)
- IsRead (BOOLEAN)

### Payment Service (payment_db)

**Payments**
- Id (UUID, PK)
- OrderId (UUID)
- CustomerId (UUID)
- Amount (DECIMAL 18,2)
- Method (VARCHAR 50) - credit_card, bank_transfer, etc.
- Status (VARCHAR 50) - pending, paid, failed
- CreatedAt (TIMESTAMP)
- PaidAt (TIMESTAMP)
- TransactionId (VARCHAR 100)

## NATS Event Flow

### Event Flow: Order Pending → Notification Service & Payment Service

**Condition:** Order created with status = pending

**Alur:**
1. Customer creates an order
2. Order data is saved in Commerce Service
3. Commerce Service validates order status
4. If status = pending:
   - Commerce Service publishes `order.created` event to NATS Subject
   - Notification Service subscribes to NATS Subject
   - Notification Service saves notification data
   - Marks that order needs payment
   - Payment Service subscribes to NATS Subject
   - Payment Service creates payment bill
   - Inserts data into payment table
5. Process completed

## API Endpoints

### Commerce Service (Port 5001)

**Products**
- `GET /api/products` - Get all active products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product (Admin)
- `PUT /api/products/{id}` - Update product (Admin)
- `DELETE /api/products/{id}` - Delete product (Admin)

**Categories**
- `GET /api/categories` - Get all active categories
- `GET /api/categories/{id}` - Get category by ID
- `POST /api/categories` - Create new category (Admin)
- `PUT /api/categories/{id}` - Update category (Admin)
- `DELETE /api/categories/{id}` - Delete category (Admin)

**Customers**
- `GET /api/customers` - Get all active customers
- `GET /api/customers/{id}` - Get customer by ID
- `GET /api/customers/{id}/orders` - Get customer orders
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{id}` - Update customer
- `DELETE /api/customers/{id}` - Delete customer

**Orders**
- `GET /api/orders` - Get all orders
- `GET /api/orders/{id}` - Get order by ID
- `POST /api/orders` - Create new order (Customer)
- `PUT /api/orders/{id}/status` - Update order status (Admin)

### Notification Service (Port 5002)

- `GET /api/notifications` - Get all notifications (Admin)
- `GET /api/notifications/{id}` - Get notification by ID (Admin)

### Payment Service (Port 5003)

- `GET /api/payments` - Get all payments (Admin)
- `GET /api/payments/{id}` - Get payment by ID (Admin)
- `PUT /api/payments/{id}/status` - Update payment status (Admin)

## Running the Project

### Prerequisites

- Docker Desktop
- .NET 8.0 SDK (for local development)

### Start Services

```bash
docker compose up --build
```

### Access Services

- **Commerce API**: http://localhost:5001/swagger
- **Notification API**: http://localhost:5002/swagger
- **Payment API**: http://localhost:5003/swagger
- **NATS Monitoring**: http://localhost:8222

### Example Usage

1. **Create a Category**
```bash
curl -X POST http://localhost:5001/api/categories \
  -H "Content-Type: application/json" \
  -d '{"name": "Electronics", "description": "Electronic devices"}'
```

2. **Create a Product**
```bash
curl -X POST http://localhost:5001/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop",
    "price": 15000000,
    "stock": 10,
    "description": "High-performance laptop",
    "categoryId": "category-id-here"
  }'
```

3. **Create a Customer**
```bash
curl -X POST http://localhost:5001/api/customers \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john@example.com",
    "phone": "08123456789",
    "address": "Jl. Example No. 123"
  }'
```

4. **Create an Order**
```bash
curl -X POST http://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "customer-id-here",
    "items": [
      {
        "productId": "product-id-here",
        "quantity": 2
      }
    ]
  }'
```

## Event Flow Example

When an order is created with status "pending":

1. **Commerce Service** receives the order and publishes to NATS:
   ```
   Subject: order.created
   Data: {
     "orderId": "...",
     "customerId": "...",
     "totalAmount": 150000,
     "status": "pending",
     "createdAt": "...",
     "items": [...]
   }
   ```

2. **Notification Service** receives the event:
   - Creates notification: "Order ... created. Total amount: $150000. Please complete payment."
   - Logs: 📧 Notification: Order ... created for customer ..., amount $150000, status pending

3. **Payment Service** receives the event:
   - Creates payment record with status "pending"
   - Logs: 💳 Payment: Created payment for order ..., amount $150000, status pending

4. **Commerce Service** (local subscriber) also receives the event:
   - Logs: 📩 Notification: Order ... created, status pending

## Development

### Building Individual Services

```bash
# Commerce Service
cd commerce-service/Commerce.Api
dotnet build
dotnet run

# Notification Service
cd notification-service/Notification.Api
dotnet build
dotnet run

# Payment Service
cd payment-service/Payment.Api
dotnet build
dotnet run
```

### Testing with Swagger

1. Start the services with `docker compose up`
2. Open http://localhost:5001/swagger
3. Create a category first
4. Create a customer
5. Create products
6. Create an order
7. Check the Docker logs to see the event flow

## Troubleshooting

### Services not connecting to NATS
- Ensure NATS container is running: `docker ps | grep nats`
- Check NATS logs: `docker logs nats`
- Verify NATS URL in appsettings.json matches docker-compose.yml

### Database connection issues
- Ensure PostgreSQL container is running: `docker ps | grep postgres`
- Check PostgreSQL logs: `docker logs postgres`
- Verify connection strings in appsettings.json

### Port conflicts
- Check if ports 5001, 5002, 5003, 4222, 5432 are available
- Modify ports in docker-compose.yml if needed

### Build errors
- Ensure all .csproj files have the required package references
- Run `dotnet restore` in each service directory
- Check for missing dependencies

## Architecture Benefits

- **Event-Driven**: Services communicate asynchronously via NATS
- **Scalable**: Each service can be scaled independently
- **Decoupled**: Services don't directly call each other
- **Resilient**: NATS provides message persistence and delivery guarantees
- **Database-per-Service**: Each service has its own database for loose coupling
- **Observable**: NATS monitoring interface for debugging

## License

MIT
