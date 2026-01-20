-- Create databases
CREATE DATABASE commerce_db;
CREATE DATABASE notification_db;
CREATE DATABASE payment_db;

-- Commerce Database Tables
\c commerce_db;

CREATE TABLE IF NOT EXISTS "Categories" (
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(500),
    "CreatedAt" TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP,
    "IsActive" BOOLEAN NOT NULL DEFAULT true
);

CREATE TABLE IF NOT EXISTS "Products" (
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL,
    "Price" DECIMAL(18,2) NOT NULL,
    "Stock" INTEGER NOT NULL,
    "Description" VARCHAR(1000),
    "CategoryId" UUID NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP,
    "IsActive" BOOLEAN NOT NULL DEFAULT true,
    FOREIGN KEY ("CategoryId") REFERENCES "Categories"("Id")
);

CREATE TABLE IF NOT EXISTS "Customers" (
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(200) NOT NULL,
    "Email" VARCHAR(200) NOT NULL,
    "Phone" VARCHAR(20),
    "Address" VARCHAR(500),
    "CreatedAt" TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP,
    "IsActive" BOOLEAN NOT NULL DEFAULT true
);

CREATE TABLE IF NOT EXISTS "Orders" (
    "Id" UUID PRIMARY KEY,
    "CustomerId" UUID NOT NULL,
    "TotalAmount" DECIMAL(18,2) NOT NULL,
    "Status" VARCHAR(50) NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP,
    "CompletedAt" TIMESTAMP,
    FOREIGN KEY ("CustomerId") REFERENCES "Customers"("Id")
);

CREATE TABLE IF NOT EXISTS "OrderItems" (
    "Id" UUID PRIMARY KEY,
    "OrderId" UUID NOT NULL,
    "ProductId" UUID NOT NULL,
    "Quantity" INTEGER NOT NULL,
    "UnitPrice" DECIMAL(18,2) NOT NULL,
    "Subtotal" DECIMAL(18,2) NOT NULL,
    FOREIGN KEY ("OrderId") REFERENCES "Orders"("Id"),
    FOREIGN KEY ("ProductId") REFERENCES "Products"("Id")
);

-- Notification Database Tables
\c notification_db;

CREATE TABLE IF NOT EXISTS "Notifications" (
    "Id" UUID PRIMARY KEY,
    "OrderId" UUID NOT NULL,
    "CustomerId" UUID NOT NULL,
    "Type" VARCHAR(50) NOT NULL,
    "Message" VARCHAR(1000) NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL,
    "IsRead" BOOLEAN NOT NULL DEFAULT false
);

-- Payment Database Tables
\c payment_db;

CREATE TABLE IF NOT EXISTS "Payments" (
    "Id" UUID PRIMARY KEY,
    "OrderId" UUID NOT NULL,
    "CustomerId" UUID NOT NULL,
    "Amount" DECIMAL(18,2) NOT NULL,
    "Method" VARCHAR(50) NOT NULL,
    "Status" VARCHAR(50) NOT NULL,
    "CreatedAt" TIMESTAMP NOT NULL,
    "PaidAt" TIMESTAMP,
    "TransactionId" VARCHAR(100)
);
