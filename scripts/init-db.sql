-- HolBill Database Initialization Script
-- This script runs automatically when the PostgreSQL container starts

-- Create extensions
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pgcrypto";

-- Grant privileges (the database and user are created by environment variables)
-- Additional setup can be added here

-- Create schemas if needed (optional for future multi-tenant physical separation)
-- CREATE SCHEMA IF NOT EXISTS holbill;

-- Log successful initialization
DO $$
BEGIN
    RAISE NOTICE 'HolBill database initialized successfully at %', NOW();
END $$;
