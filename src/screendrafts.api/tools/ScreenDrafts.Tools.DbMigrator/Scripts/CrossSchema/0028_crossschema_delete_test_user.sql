-- One-time data fix: removes the leftover test user harlansiegel@test.com, which has no Keycloak account,
-- plus the person and guest drafter created for it at registration. It never drafted, hosted or predicted.
-- Audit rows and inbox/outbox messages are history and stay.
-- Matches on id and public_id, not email: TEST scrubs emails. Idempotent; skips on a database without the user.
-- Raises, and rolls back, if anything has been attached to the person since this was written.
-- No explicit transaction: the DbMigrator cross-schema runner wraps every script in one.

DO $$
DECLARE
  v_user_id          uuid := 'afac4f56-a0dd-484b-88ea-4d898262ed27';
  v_user_public_id   text := 'u_Q6sGrCfD79shbNW';
  v_person_id        uuid := 'b0472b4c-ca07-4646-b2ba-efc1089acaed';
  v_guest_drafter_id uuid := '28d5e847-c7b2-47b8-84f3-33db85dbd710';
BEGIN
  IF NOT EXISTS (SELECT 1 FROM users.users WHERE id = v_user_id AND public_id = v_user_public_id) THEN
    RAISE NOTICE 'Test user % not found; skipping.', v_user_public_id;
    RETURN;
  END IF;

  -- hosts.person_id cascades on delete, so check before touching the person.
  IF EXISTS (SELECT 1 FROM drafts.drafters WHERE person_id = v_person_id)
     OR EXISTS (SELECT 1 FROM drafts.hosts WHERE person_id = v_person_id)
     OR EXISTS (SELECT 1 FROM drafts.prediction_contestants WHERE person_id = v_person_id)
     OR EXISTS (SELECT 1 FROM drafts.draft_prediction_sets WHERE submitted_by_person_id = v_person_id) THEN
    RAISE EXCEPTION 'Person % is in use as a drafter, host or predictor. Not deleting.', v_person_id;
  END IF;

  DELETE FROM guest_drafts.drafters WHERE id = v_guest_drafter_id AND user_id = v_user_id;
  DELETE FROM drafts.people WHERE id = v_person_id AND user_id = v_user_id;

  DELETE FROM administration.user_roles WHERE user_id = v_user_id;
  DELETE FROM users.user_permissions WHERE user_id = v_user_id;
  DELETE FROM users.email_bootstrap_claims WHERE user_id = v_user_id;
  DELETE FROM users.users WHERE id = v_user_id;  -- users.user_roles cascades

  RAISE NOTICE 'Deleted test user %.', v_user_public_id;
END $$;
