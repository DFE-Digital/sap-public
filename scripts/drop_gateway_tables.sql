-- drop_gateway_tables.sql
-- One off removal of database gateway tables

-- DO NOT run until user researchers have confirmed the email addresses are no longer needed AND
-- any data retention requirements have been met.

-- Run: manually

BEGIN;

DROP TABLE IF EXISTS gateway_user_audit;
DROP TABLE IF EXISTS gateway_user;
DROP TABLE IF EXISTS gateway_local_authority;
DROP TABLE IF EXISTS gateway_settings;

COMMIT;
