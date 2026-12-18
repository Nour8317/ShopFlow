-- Runs only when the PostgreSQL data volume is empty (first start).
-- One database per service. No service may read another service's database.
CREATE DATABASE identity_db;
CREATE DATABASE catalog_db;
CREATE DATABASE inventory_db;
CREATE DATABASE order_db;
CREATE DATABASE payment_db;
CREATE DATABASE notification_db;
