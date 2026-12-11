-- One-time data fix: Wynter Mitchell was a phantom drafter on the Sidney Poitier mini-Mega (part dp_3GDG8Yr6ByMahrV).
-- She cancelled and gave her #1 pick to the show. The film (The Defiant Ones) was played by Maureen Lee Lenker and
-- drew an automatic veto because it was not played in the top 4. The pick stays credited to Maureen. A phantom
-- drafter makes no picks; she only issues the auto-veto.
--
-- The archive recorded Wynter as a normal drafter: the auto-veto was charged to her (vetoes_used 1), she rolled
-- out 0, and she counted an appearance.
--
-- What changes:
--   Drafts    Wynter's participant row: is_phantom = true, vetoes_used 1 -> 0. She keeps vetoes_rolling_in 1,
--             starting 0, awarded 0, so she now rolls 1 veto out of this part.
--             The veto row stays issued by Wynter (this part has no community participant to issue it from);
--             it is no longer charged to her. The pick stays with Maureen.
--   Reporting drafter_canonical_appearances: Wynter's row for this part is removed if present, and her honorific
--             row is recounted. A phantom is not an appearance.
-- pick_facts, pick_credit_facts and veto_facts are unchanged: the pick is Maureen's and Wynter already shows as
-- the vetoer. Her vetoes-issued stat keeps counting it.
--
-- Rolling-in values on later parts were stored when those parts started, so they stay as they are. The manual
-- award on her latest part stays too.
--
-- Needs drafts.draft_part_participants.is_phantom, so it runs after the phantom-drafter schema migration.
-- Idempotent. Raises, and rolls back, when a lookup finds zero or several rows or the data is not in the expected
-- before-state. Skips quietly on a database without this part. Reporting writes publish no events, so no emails
-- go out. After running, clear the Redis cache (record-book keys, spotlight, site stats 24h key, Titles tab).
-- No explicit transaction: the DbMigrator cross-schema runner wraps every script in one.

DO $$
DECLARE
  v_part_public_id    text := 'dp_3GDG8Yr6ByMahrV';
  v_drafter_public_id text := 'dr_nDdLHy69ds2Gs6L';

  v_part_id        uuid;
  v_dpp_id         uuid;
  v_drafter_id     uuid;
  v_starting       int;
  v_awarded        int;
  v_used           int;
  v_is_phantom     boolean;
  v_n              int;
  v_old_count      int;
  v_old_tier       int;
  v_new_count      int;
  v_new_tier       int;
BEGIN
  SELECT dp.id INTO v_part_id
  FROM drafts.draft_parts dp
  WHERE dp.public_id = v_part_public_id;

  IF v_part_id IS NULL THEN
    RAISE NOTICE 'Part % not found; skipping (database without this draft).', v_part_public_id;
    RETURN;
  END IF;

  -- Wynter's participant row on the part.
  SELECT dpp.id, dpp.participant_id_value, dpp.starting_vetoes, dpp.awarded_vetoes, dpp.vetoes_used, dpp.is_phantom
  INTO STRICT v_dpp_id, v_drafter_id, v_starting, v_awarded, v_used, v_is_phantom
  FROM drafts.draft_part_participants dpp
  JOIN drafts.drafters dr ON dr.id = dpp.participant_id_value
  WHERE dpp.draft_part_id = v_part_id
    AND dpp.participant_kind_value = 0
    AND dr.public_id = v_drafter_public_id;

  IF NOT v_is_phantom THEN
    IF v_starting <> 0 OR v_awarded <> 0 OR v_used <> 1 THEN
      RAISE EXCEPTION 'Unexpected veto state for % on %: starting %, awarded %, used % (expected 0, 0, 1).',
        v_drafter_public_id, v_part_public_id, v_starting, v_awarded, v_used;
    END IF;

    UPDATE drafts.draft_part_participants
    SET is_phantom = true,
        vetoes_used = 0
    WHERE id = v_dpp_id;

    RAISE NOTICE 'Wynter marked phantom on %; vetoes_used 1 -> 0.', v_part_public_id;
  END IF;

  -- Reporting: a phantom is not an appearance.
  DELETE FROM reporting.drafter_canonical_appearances
  WHERE drafter_id_value = v_drafter_id
    AND draft_part_public_id = v_part_public_id;

  GET DIAGNOSTICS v_n = ROW_COUNT;

  IF v_n > 0 THEN
    SELECT appearance_count, honorific INTO v_old_count, v_old_tier
    FROM reporting.drafter_honorifics
    WHERE drafter_id_value = v_drafter_id;

    IF v_old_count IS NOT NULL THEN
      v_new_count := GREATEST(v_old_count - 1, 0);
      v_new_tier := CASE
        WHEN v_new_count >= 20 THEN 4
        WHEN v_new_count >= 15 THEN 3
        WHEN v_new_count >= 10 THEN 2
        WHEN v_new_count >= 5  THEN 1
        ELSE 0
      END;

      UPDATE reporting.drafter_honorifics
      SET appearance_count = v_new_count,
          honorific        = v_new_tier,
          update_at_utc    = now()
      WHERE drafter_id_value = v_drafter_id;

      RAISE NOTICE 'Wynter appearance row removed; count % -> %, tier % -> %.',
        v_old_count, v_new_count, v_old_tier, v_new_tier;

      IF v_new_tier <> v_old_tier THEN
        RAISE NOTICE 'Her honorific tier changed. drafters_honorifics_history was NOT touched; review it.';
      END IF;
    END IF;
  END IF;
END $$;
