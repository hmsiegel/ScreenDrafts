-- users:manage guards the admin user endpoints (list, add/remove role, password reset,
-- register drafter). users:update cannot: every role holds it for editing one's own profile.
-- Safe to re-run.

-- 1. Add the permission
INSERT INTO administration.permissions (code)
VALUES ('users:manage')
ON CONFLICT (code) DO NOTHING;

-- 2. Admin roles only
INSERT INTO administration.role_permissions (permission_code, role_name)
VALUES
  ('users:manage', 'Administrator'),
  ('users:manage', 'SuperAdministrator')
ON CONFLICT DO NOTHING;

-- 3. Backfill the users.user_permissions read model
INSERT INTO users.user_permissions (user_id, permission_code)
SELECT ur.user_id, rp.permission_code
FROM administration.role_permissions rp
JOIN administration.user_roles ur ON ur.role_name = rp.role_name
WHERE rp.permission_code = 'users:manage'
ON CONFLICT DO NOTHING;
