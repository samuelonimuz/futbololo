-- Grant all privileges to hattrick user
GRANT ALL PRIVILEGES ON DATABASE hattrick TO hattrick;

-- Connect to hattrick database and grant schema permissions
\c hattrick
GRANT ALL PRIVILEGES ON SCHEMA public TO hattrick;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO hattrick;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO hattrick;

-- Set default privileges for future objects
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT ALL ON TABLES TO hattrick;
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT ALL ON SEQUENCES TO hattrick;
