-- Change-password requests were audited with their bodies, which hold the
-- current and new password in plaintext. Keep the rows, drop the bodies.
UPDATE audit.http_audit_logs
SET request_body = NULL
WHERE route ILIKE '/users/profile/password%'
  AND request_body IS NOT NULL;
