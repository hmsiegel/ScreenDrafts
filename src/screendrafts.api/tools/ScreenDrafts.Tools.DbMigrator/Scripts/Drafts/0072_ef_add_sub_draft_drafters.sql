DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'drafts') THEN
        CREATE SCHEMA drafts;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS drafts."__EFMigrationsHistory" (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'drafts') THEN
            CREATE SCHEMA drafts;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.campaigns (
        id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        slug character varying(100) NOT NULL,
        name character varying(200) NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        is_deleted boolean NOT NULL,
        CONSTRAINT pk_campaigns PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.categories (
        id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        name character varying(100) NOT NULL,
        description character varying(500),
        created_on_utc timestamp with time zone NOT NULL,
        modified_on_utc timestamp with time zone,
        is_deleted boolean NOT NULL,
        CONSTRAINT pk_categories PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.drafter_teams (
        id uuid NOT NULL,
        name character varying(100) NOT NULL,
        number_of_drafters integer NOT NULL,
        CONSTRAINT pk_drafter_teams PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.inbox_message_consumers (
        inbox_message_id uuid NOT NULL,
        name character varying(500) NOT NULL,
        CONSTRAINT pk_inbox_message_consumers PRIMARY KEY (inbox_message_id, name)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.inbox_messages (
        id uuid NOT NULL,
        type text NOT NULL,
        content jsonb NOT NULL,
        occurred_on_utc timestamp with time zone NOT NULL,
        processed_on_utc timestamp with time zone,
        error text,
        CONSTRAINT pk_inbox_messages PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.movies (
        id uuid NOT NULL,
        movie_title text NOT NULL,
        imdb_id text NOT NULL,
        CONSTRAINT pk_movies PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.outbox_message_consumers (
        outbox_message_id uuid NOT NULL,
        name character varying(500) NOT NULL,
        CONSTRAINT pk_outbox_message_consumers PRIMARY KEY (outbox_message_id, name)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.outbox_messages (
        id uuid NOT NULL,
        type text NOT NULL,
        content jsonb NOT NULL,
        occurred_on_utc timestamp with time zone NOT NULL,
        processed_on_utc timestamp with time zone,
        error text,
        CONSTRAINT pk_outbox_messages PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.people (
        id uuid NOT NULL,
        user_id uuid,
        public_id text NOT NULL,
        first_name text NOT NULL,
        last_name text NOT NULL,
        display_name text,
        CONSTRAINT pk_people PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.series (
        id uuid NOT NULL,
        name character varying(200) NOT NULL,
        public_id character varying(19) NOT NULL,
        kind integer NOT NULL,
        canonical_policy integer NOT NULL,
        continuity_scope integer NOT NULL,
        continuity_date_rule integer NOT NULL,
        default_draft_type integer,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        allowed_draft_types integer NOT NULL,
        CONSTRAINT pk_series PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.movie_versions (
        id uuid NOT NULL,
        name character varying(100) NOT NULL,
        movie_id uuid NOT NULL,
        CONSTRAINT pk_movie_versions PRIMARY KEY (id),
        CONSTRAINT fk_movie_versions_movies_movie_id FOREIGN KEY (movie_id) REFERENCES drafts.movies (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.drafters (
        id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        person_id uuid NOT NULL,
        is_retired boolean NOT NULL,
        retired_at_utc timestamp with time zone,
        CONSTRAINT pk_drafters PRIMARY KEY (id),
        CONSTRAINT fk_drafters_people_person_id FOREIGN KEY (person_id) REFERENCES drafts.people (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.hosts (
        id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        person_id uuid NOT NULL,
        CONSTRAINT pk_hosts PRIMARY KEY (id),
        CONSTRAINT fk_hosts_people_person_id FOREIGN KEY (person_id) REFERENCES drafts.people (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.drafts (
        id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        title character varying(255) NOT NULL,
        description text,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        series_id uuid NOT NULL,
        draft_type integer NOT NULL,
        draft_status integer NOT NULL,
        campaign_id uuid,
        CONSTRAINT pk_drafts PRIMARY KEY (id),
        CONSTRAINT fk_drafts_campaigns_campaign_id FOREIGN KEY (campaign_id) REFERENCES drafts.campaigns (id) ON DELETE SET NULL,
        CONSTRAINT fk_drafts_series_series_id FOREIGN KEY (series_id) REFERENCES drafts.series (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.drafter_team_drafter (
        drafter_id uuid NOT NULL,
        drafter_team_id uuid NOT NULL,
        CONSTRAINT pk_drafter_team_drafter PRIMARY KEY (drafter_id, drafter_team_id),
        CONSTRAINT fk_drafter_team_drafter_drafter_teams_drafter_team_id FOREIGN KEY (drafter_team_id) REFERENCES drafts.drafter_teams (id) ON DELETE CASCADE,
        CONSTRAINT fk_drafter_team_drafter_drafters_drafter_id FOREIGN KEY (drafter_id) REFERENCES drafts.drafters (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.draft_categories (
        draft_id uuid NOT NULL,
        category_id uuid NOT NULL,
        CONSTRAINT pk_draft_categories PRIMARY KEY (draft_id, category_id),
        CONSTRAINT fk_draft_categories_categories_category_id FOREIGN KEY (category_id) REFERENCES drafts.categories (id) ON DELETE RESTRICT,
        CONSTRAINT fk_draft_categories_drafts_draft_id FOREIGN KEY (draft_id) REFERENCES drafts.drafts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.draft_parts (
        id uuid NOT NULL,
        draft_id uuid NOT NULL,
        part_index integer NOT NULL,
        status integer NOT NULL,
        scheduled_for_utc timestamp with time zone,
        series_id uuid NOT NULL,
        draft_type integer NOT NULL,
        min_position integer NOT NULL,
        max_position integer NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        movie_version_policy_type integer NOT NULL,
        CONSTRAINT pk_draft_parts PRIMARY KEY (id),
        CONSTRAINT fk_draft_parts_drafts_draft_id FOREIGN KEY (draft_id) REFERENCES drafts.drafts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.draft_hosts (
        draft_part_id uuid NOT NULL,
        host_id uuid NOT NULL,
        role integer NOT NULL,
        CONSTRAINT pk_draft_hosts PRIMARY KEY (draft_part_id, host_id),
        CONSTRAINT fk_draft_hosts_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE,
        CONSTRAINT fk_draft_hosts_hosts_host_id FOREIGN KEY (host_id) REFERENCES drafts.hosts (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.draft_part_participants (
        id uuid NOT NULL,
        draft_part_id uuid NOT NULL,
        participant_id_value uuid NOT NULL,
        participant_kind_value integer NOT NULL,
        starting_vetoes integer NOT NULL,
        rollover_veto integer NOT NULL,
        rollover_veto_override integer NOT NULL,
        trivia_vetoes integer NOT NULL,
        trivia_veto_overrides integer NOT NULL,
        commissioner_overrides integer NOT NULL,
        vetoes_used integer NOT NULL,
        veto_overrides_used integer NOT NULL,
        CONSTRAINT pk_draft_part_participants PRIMARY KEY (id),
        CONSTRAINT fk_draft_part_participants_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.draft_part_required_movie_versions (
        id uuid NOT NULL,
        movie_id uuid NOT NULL,
        version_name character varying(100) NOT NULL,
        draft_part_id uuid NOT NULL,
        CONSTRAINT pk_draft_part_required_movie_versions PRIMARY KEY (id),
        CONSTRAINT fk_draft_part_required_movie_versions_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.draft_releases (
        part_id uuid NOT NULL,
        release_channel integer NOT NULL,
        release_date date NOT NULL,
        episode_number integer,
        created_on_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_draft_releases PRIMARY KEY (part_id, release_channel, release_date),
        CONSTRAINT fk_draft_releases_draft_parts_part_id FOREIGN KEY (part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.game_boards (
        id uuid NOT NULL,
        draft_part_id uuid NOT NULL,
        CONSTRAINT pk_game_boards PRIMARY KEY (id),
        CONSTRAINT fk_game_boards_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.trivia_results (
        id uuid NOT NULL,
        draft_part_id uuid NOT NULL,
        position integer NOT NULL,
        questions_won integer NOT NULL,
        participant_kind integer NOT NULL,
        participant_id uuid NOT NULL,
        CONSTRAINT pk_trivia_results PRIMARY KEY (id),
        CONSTRAINT fk_trivia_results_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.draft_positions (
        id uuid NOT NULL,
        game_board_id uuid NOT NULL,
        name character varying(50) NOT NULL,
        picks text NOT NULL,
        has_bonus_veto boolean NOT NULL,
        has_bonus_veto_override boolean NOT NULL,
        assigned_to_id uuid,
        assigned_to_kind integer,
        CONSTRAINT pk_draft_positions PRIMARY KEY (id),
        CONSTRAINT fk_draft_positions_game_boards_game_board_id FOREIGN KEY (game_board_id) REFERENCES drafts.game_boards (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.commissioner_overrides (
        id uuid NOT NULL,
        pick_id uuid NOT NULL,
        CONSTRAINT pk_commissioner_overrides PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.picks (
        id uuid NOT NULL,
        position integer NOT NULL,
        play_order integer NOT NULL,
        movie_id uuid NOT NULL,
        movie_version_name character varying(100),
        draft_part_id uuid NOT NULL,
        played_by_participant_id uuid NOT NULL,
        commissioner_override_id uuid NOT NULL,
        CONSTRAINT pk_picks PRIMARY KEY (id),
        CONSTRAINT fk_picks_commissioner_overrides_commissioner_override_id FOREIGN KEY (commissioner_override_id) REFERENCES drafts.commissioner_overrides (id) ON DELETE CASCADE,
        CONSTRAINT fk_picks_draft_part_participants_played_by_participant_id FOREIGN KEY (played_by_participant_id) REFERENCES drafts.draft_part_participants (id) ON DELETE RESTRICT,
        CONSTRAINT fk_picks_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE,
        CONSTRAINT fk_picks_movies_movie_id FOREIGN KEY (movie_id) REFERENCES drafts.movies (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.vetoes (
        id uuid NOT NULL,
        target_pick_id uuid NOT NULL,
        issued_by_participant_id uuid NOT NULL,
        is_overridden boolean NOT NULL,
        occurred_on timestamp with time zone NOT NULL,
        note character varying(1000),
        CONSTRAINT pk_vetoes PRIMARY KEY (id),
        CONSTRAINT fk_vetoes_draft_part_participants_issued_by_participant_id FOREIGN KEY (issued_by_participant_id) REFERENCES drafts.draft_part_participants (id) ON DELETE RESTRICT,
        CONSTRAINT fk_vetoes_picks_target_pick_id FOREIGN KEY (target_pick_id) REFERENCES drafts.picks (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE TABLE drafts.veto_overrides (
        id uuid NOT NULL,
        veto_id uuid NOT NULL,
        issued_by_participant_id uuid NOT NULL,
        CONSTRAINT pk_veto_overrides PRIMARY KEY (id),
        CONSTRAINT fk_veto_overrides_draft_part_participants_issued_by_participan FOREIGN KEY (issued_by_participant_id) REFERENCES drafts.draft_part_participants (id) ON DELETE RESTRICT,
        CONSTRAINT fk_veto_overrides_vetoes_veto_id FOREIGN KEY (veto_id) REFERENCES drafts.vetoes (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_campaigns_id ON drafts.campaigns (id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_campaigns_public_id ON drafts.campaigns (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_campaigns_slug ON drafts.campaigns (slug);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_categories_public_id ON drafts.categories (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_commissioner_overrides_pick_id ON drafts.commissioner_overrides (pick_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_draft_categories_category_id ON drafts.draft_categories (category_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_draft_hosts_host_id ON drafts.draft_hosts (host_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ux_draft_hosts_one_primary_per_draft_part ON drafts.draft_hosts (draft_part_id) WHERE role = 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ux_draft_part_participants_unique ON drafts.draft_part_participants (draft_part_id, participant_id_value, participant_kind_value);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_draft_part_required_movie_versions_draft_part_id_movie_id ON drafts.draft_part_required_movie_versions (draft_part_id, movie_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_draft_parts_draft_id_part_index ON drafts.draft_parts (draft_id, part_index);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_draft_positions_game_board_id ON drafts.draft_positions (game_board_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_draft_releases_release_channel_release_date ON drafts.draft_releases (release_channel, release_date);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ux_draft_releases_mainfeed_episode_number ON drafts.draft_releases (episode_number) WHERE release_channel = 0 AND episode_number is not null;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_drafter_team_drafter_drafter_team_id ON drafts.drafter_team_drafter (drafter_team_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_drafters_person_id ON drafts.drafters (person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_drafters_public_id ON drafts.drafters (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_drafts_campaign_id ON drafts.drafts (campaign_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_drafts_public_id ON drafts.drafts (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_drafts_series_id ON drafts.drafts (series_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_game_boards_draft_part_id ON drafts.game_boards (draft_part_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_hosts_person_id ON drafts.hosts (person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_hosts_public_id ON drafts.hosts (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_movie_versions_movie_id_name ON drafts.movie_versions (movie_id, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_people_public_id ON drafts.people (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_picks_commissioner_override_id ON drafts.picks (commissioner_override_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_picks_draft_part_id_play_order ON drafts.picks (draft_part_id, play_order);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_picks_draft_part_id_position ON drafts.picks (draft_part_id, position);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_picks_movie_id ON drafts.picks (movie_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_picks_played_by_participant_id_play_order ON drafts.picks (played_by_participant_id, play_order);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_series_public_id ON drafts.series (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_trivia_results_draft_part_id ON drafts.trivia_results (draft_part_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE INDEX ix_veto_overrides_issued_by_participant_id ON drafts.veto_overrides (issued_by_participant_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_veto_overrides_veto_id ON drafts.veto_overrides (veto_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_veto_overrides_veto_id_issued_by_participant_id ON drafts.veto_overrides (veto_id, issued_by_participant_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_vetoes_issued_by_participant_id_target_pick_id ON drafts.vetoes (issued_by_participant_id, target_pick_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    CREATE UNIQUE INDEX ix_vetoes_target_pick_id ON drafts.vetoes (target_pick_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    ALTER TABLE drafts.commissioner_overrides ADD CONSTRAINT fk_commissioner_overrides_picks_pick_id FOREIGN KEY (pick_id) REFERENCES drafts.picks (id) ON DELETE CASCADE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260209151650_Initial_Drafts') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260209151650_Initial_Drafts', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260211122547_Add_PlayedByParticipantIdentity_ToPicks') THEN
    ALTER TABLE drafts.picks ADD played_by_participant_id_value uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260211122547_Add_PlayedByParticipantIdentity_ToPicks') THEN
    ALTER TABLE drafts.picks ADD played_by_participant_kind_value integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260211122547_Add_PlayedByParticipantIdentity_ToPicks') THEN
    CREATE INDEX ix_picks_draft_part_id_played_by_participant_id_value_played_b ON drafts.picks (draft_part_id, played_by_participant_id_value, played_by_participant_kind_value);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260211122547_Add_PlayedByParticipantIdentity_ToPicks') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260211122547_Add_PlayedByParticipantIdentity_ToPicks', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260212121413_RemoveCommissionerOverrideIdFromPick') THEN
    ALTER TABLE drafts.picks DROP CONSTRAINT fk_picks_commissioner_overrides_commissioner_override_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260212121413_RemoveCommissionerOverrideIdFromPick') THEN
    DROP INDEX drafts.ix_veto_overrides_veto_id_issued_by_participant_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260212121413_RemoveCommissionerOverrideIdFromPick') THEN
    DROP INDEX drafts.ix_picks_commissioner_override_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260212121413_RemoveCommissionerOverrideIdFromPick') THEN
    ALTER TABLE drafts.picks DROP COLUMN commissioner_override_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260212121413_RemoveCommissionerOverrideIdFromPick') THEN
    ALTER TABLE drafts.draft_parts ALTER COLUMN min_position DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260212121413_RemoveCommissionerOverrideIdFromPick') THEN
    ALTER TABLE drafts.draft_parts ALTER COLUMN max_position DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260212121413_RemoveCommissionerOverrideIdFromPick') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260212121413_RemoveCommissionerOverrideIdFromPick', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN
    ALTER TABLE drafts.draft_releases DROP CONSTRAINT pk_draft_releases;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN
    DROP INDEX drafts.ux_draft_releases_mainfeed_episode_number;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN
    ALTER TABLE drafts.draft_releases ADD draft_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN

              UPDATE drafts.draft_releases dr
              SET draft_id = dp.draft_id
              FROM drafts.draft_parts dp
              WHERE dp.id = dr.part_id AND dr.draft_id IS NULL;
              
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN

              ALTER TABLE drafts.draft_releases
              ALTER COLUMN draft_id SET NOT NULL;
              
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN
    ALTER TABLE drafts.draft_releases ADD CONSTRAINT pk_draft_releases PRIMARY KEY (part_id, release_channel);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN
    CREATE INDEX ix_draft_releases_draft_id ON drafts.draft_releases (draft_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN
    CREATE UNIQUE INDEX ux_draft_releases_channel_episode_number ON drafts.draft_releases (release_channel, episode_number, draft_id) WHERE episode_number is not null;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN
    ALTER TABLE drafts.draft_releases ADD CONSTRAINT fk_draft_releases_drafts_draft_id FOREIGN KEY (draft_id) REFERENCES drafts.drafts (id) ON DELETE CASCADE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260213185309_Update_EpisodeNumber_Draft_DraftPart') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260213185309_Update_EpisodeNumber_Draft_DraftPart', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260214150842_Add_DraftChannelRelease') THEN
    ALTER TABLE drafts.draft_releases DROP CONSTRAINT fk_draft_releases_drafts_draft_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260214150842_Add_DraftChannelRelease') THEN
    DROP INDEX drafts.ix_draft_releases_draft_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260214150842_Add_DraftChannelRelease') THEN
    DROP INDEX drafts.ux_draft_releases_channel_episode_number;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260214150842_Add_DraftChannelRelease') THEN
    ALTER TABLE drafts.draft_releases DROP COLUMN draft_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260214150842_Add_DraftChannelRelease') THEN
    ALTER TABLE drafts.draft_releases DROP COLUMN episode_number;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260214150842_Add_DraftChannelRelease') THEN
    CREATE TABLE drafts.draft_channel_releases (
        draft_id uuid NOT NULL,
        release_channel integer NOT NULL,
        episode_number integer,
        created_on_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_draft_channel_releases PRIMARY KEY (draft_id, release_channel),
        CONSTRAINT fk_draft_channel_releases_drafts_draft_id FOREIGN KEY (draft_id) REFERENCES drafts.drafts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260214150842_Add_DraftChannelRelease') THEN
    CREATE UNIQUE INDEX ux_draft_channel_releases_channel_episode_number ON drafts.draft_channel_releases (release_channel, episode_number) WHERE episode_number is not null;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260214150842_Add_DraftChannelRelease') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260214150842_Add_DraftChannelRelease', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260215211450_Add_Series_To_DraftChannelRelease') THEN
    DROP INDEX drafts.ux_draft_channel_releases_channel_episode_number;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260215211450_Add_Series_To_DraftChannelRelease') THEN
    ALTER TABLE drafts.draft_channel_releases ADD series_id uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260215211450_Add_Series_To_DraftChannelRelease') THEN
    CREATE INDEX ix_draft_channel_releases_series_id ON drafts.draft_channel_releases (series_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260215211450_Add_Series_To_DraftChannelRelease') THEN
    CREATE UNIQUE INDEX ux_draft_channel_releases_channel_series_episode_number ON drafts.draft_channel_releases (release_channel, episode_number, series_id) WHERE episode_number is not null;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260215211450_Add_Series_To_DraftChannelRelease') THEN
    ALTER TABLE drafts.draft_channel_releases ADD CONSTRAINT fk_draft_channel_releases_series_series_id FOREIGN KEY (series_id) REFERENCES drafts.series (id) ON DELETE CASCADE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260215211450_Add_Series_To_DraftChannelRelease') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260215211450_Add_Series_To_DraftChannelRelease', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260220213402_Add_PublicIds') THEN
    ALTER TABLE drafts.drafter_teams ADD public_id character varying(100) DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260220213402_Add_PublicIds') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260220213402_Add_PublicIds', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260221163304_Update_DrafterTeams') THEN
    CREATE UNIQUE INDEX ix_drafter_teams_public_id ON drafts.drafter_teams (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260221163304_Update_DrafterTeams') THEN
    ALTER TABLE drafts.drafter_teams ALTER COLUMN public_id DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260221163304_Update_DrafterTeams') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260221163304_Update_DrafterTeams', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260222193556_Add_DraftPart_PublicId_Nullable') THEN
    ALTER TABLE drafts.draft_parts ADD public_id text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260222193556_Add_DraftPart_PublicId_Nullable') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260222193556_Add_DraftPart_PublicId_Nullable', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260222213159_Add_DraftPart_PublicId_NotNull') THEN
    UPDATE drafts.draft_parts SET public_id = '' WHERE public_id IS NULL;
    ALTER TABLE drafts.draft_parts ALTER COLUMN public_id SET NOT NULL;
    ALTER TABLE drafts.draft_parts ALTER COLUMN public_id SET DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260222213159_Add_DraftPart_PublicId_NotNull') THEN
    CREATE UNIQUE INDEX ix_draft_parts_public_id ON drafts.draft_parts (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260222213159_Add_DraftPart_PublicId_NotNull') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260222213159_Add_DraftPart_PublicId_NotNull', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226183026_AddActedByPublicIdToDraftEntities') THEN
    ALTER TABLE drafts.vetoes ADD acted_by_public_id text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226183026_AddActedByPublicIdToDraftEntities') THEN
    ALTER TABLE drafts.veto_overrides ADD acted_by_public_id text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226183026_AddActedByPublicIdToDraftEntities') THEN
    ALTER TABLE drafts.picks ADD acted_by_public_id text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226183026_AddActedByPublicIdToDraftEntities') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260226183026_AddActedByPublicIdToDraftEntities', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226211326_Add_DraftPosition_PublicId_Null') THEN
    ALTER TABLE drafts.draft_positions ADD public_id character varying(19);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226211326_Add_DraftPosition_PublicId_Null') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260226211326_Add_DraftPosition_PublicId_Null', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226230153_Add_DraftPosition_PublicId_NotNull') THEN
    UPDATE drafts.draft_positions SET public_id = '' WHERE public_id IS NULL;
    ALTER TABLE drafts.draft_positions ALTER COLUMN public_id SET NOT NULL;
    ALTER TABLE drafts.draft_positions ALTER COLUMN public_id SET DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226230153_Add_DraftPosition_PublicId_NotNull') THEN
    CREATE UNIQUE INDEX ix_draft_positions_public_id ON drafts.draft_positions (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260226230153_Add_DraftPosition_PublicId_NotNull') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260226230153_Add_DraftPosition_PublicId_NotNull', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260308202402_Add_Tmdb_Id_Null') THEN
    ALTER TABLE drafts.movies ADD tmdb_id integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260308202402_Add_Tmdb_Id_Null') THEN
    CREATE UNIQUE INDEX ix_movies_tmdb_id ON drafts.movies (tmdb_id) WHERE tmdb_id IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260308202402_Add_Tmdb_Id_Null') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260308202402_Add_Tmdb_Id_Null', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260311152702_Add_DraftBoards') THEN
    CREATE TABLE drafts.draft_boards (
        id uuid NOT NULL,
        draft_id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        participant_kind integer NOT NULL,
        participant_id uuid NOT NULL,
        CONSTRAINT pk_draft_boards PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260311152702_Add_DraftBoards') THEN
    CREATE TABLE drafts.draft_board_items (
        draft_board_id uuid NOT NULL,
        id integer GENERATED BY DEFAULT AS IDENTITY,
        tmdb_id integer NOT NULL,
        notes character varying(500),
        priority integer,
        CONSTRAINT pk_draft_board_items PRIMARY KEY (draft_board_id, id),
        CONSTRAINT fk_draft_board_items_draft_boards_draft_board_id FOREIGN KEY (draft_board_id) REFERENCES drafts.draft_boards (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260311152702_Add_DraftBoards') THEN
    CREATE UNIQUE INDEX ix_draft_board_items_draft_board_id_tmdb_id ON drafts.draft_board_items (draft_board_id, tmdb_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260311152702_Add_DraftBoards') THEN
    CREATE INDEX ix_draft_boards_draft_id ON drafts.draft_boards (draft_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260311152702_Add_DraftBoards') THEN
    CREATE UNIQUE INDEX ix_draft_boards_public_id ON drafts.draft_boards (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260311152702_Add_DraftBoards') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260311152702_Add_DraftBoards', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260312174747_Add_DraftPools') THEN
    ALTER TABLE drafts.draft_parts ADD draft_public_id text NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260312174747_Add_DraftPools') THEN
    CREATE TABLE drafts.draft_pools (
        id uuid NOT NULL,
        draft_id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        is_locked boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        CONSTRAINT pk_draft_pools PRIMARY KEY (id),
        CONSTRAINT fk_draft_pools_drafts_draft_id FOREIGN KEY (draft_id) REFERENCES drafts.drafts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260312174747_Add_DraftPools') THEN
    CREATE TABLE drafts.draft_pool_items (
        tmdb_id integer GENERATED BY DEFAULT AS IDENTITY,
        draft_pool_id uuid NOT NULL,
        CONSTRAINT pk_draft_pool_items PRIMARY KEY (draft_pool_id, tmdb_id),
        CONSTRAINT fk_draft_pool_items_draft_pools_draft_pool_id FOREIGN KEY (draft_pool_id) REFERENCES drafts.draft_pools (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260312174747_Add_DraftPools') THEN
    CREATE UNIQUE INDEX ix_draft_pools_draft_id ON drafts.draft_pools (draft_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260312174747_Add_DraftPools') THEN
    CREATE UNIQUE INDEX ix_draft_pools_public_id ON drafts.draft_pools (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260312174747_Add_DraftPools') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260312174747_Add_DraftPools', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260312201336_Remove_DraftPoolItem_TmdbId_Identity') THEN
    ALTER TABLE drafts.draft_pool_items ALTER COLUMN tmdb_id DROP IDENTITY;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260312201336_Remove_DraftPoolItem_TmdbId_Identity') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260312201336_Remove_DraftPoolItem_TmdbId_Identity', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260316113651_Add_Candidate_Lists') THEN
    CREATE TABLE drafts.candidate_list_entries (
        id uuid NOT NULL,
        draft_part_id uuid NOT NULL,
        draft_part_public_id text NOT NULL,
        tmdb_id integer NOT NULL,
        movie_id uuid,
        added_by_public_id character varying(19) NOT NULL,
        notes character varying(1000),
        created_on_utc timestamp with time zone NOT NULL,
        is_pending boolean NOT NULL,
        CONSTRAINT pk_candidate_list_entries PRIMARY KEY (id),
        CONSTRAINT fk_candidate_list_entries_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260316113651_Add_Candidate_Lists') THEN
    CREATE UNIQUE INDEX ix_candidate_list_entries_draft_part_id_tmdb_id ON drafts.candidate_list_entries (draft_part_id, tmdb_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260316113651_Add_Candidate_Lists') THEN
    CREATE INDEX ix_candidate_list_entries_tmdb_id_is_pending ON drafts.candidate_list_entries (tmdb_id, is_pending);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260316113651_Add_Candidate_Lists') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260316113651_Add_Candidate_Lists', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.picks DROP CONSTRAINT fk_picks_draft_part_participants_played_by_participant_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.vetoes DROP CONSTRAINT fk_vetoes_draft_part_participants_issued_by_participant_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.draft_part_participants RENAME COLUMN rollover_veto TO vetoes_rolling_in;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.draft_part_participants RENAME COLUMN rollover_veto_override TO veto_overrides_rolling_in;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.draft_part_participants RENAME COLUMN trivia_vetoes TO awarded_vetoes;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.draft_part_participants RENAME COLUMN trivia_veto_overrides TO awarded_veto_overrides;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.drafts ADD grants_starting_veto_per_part boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.draft_parts ADD max_community_picks integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.draft_parts ADD max_community_vetoes integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.picks ADD CONSTRAINT fk_picks_draft_part_participants_played_by_participant_id FOREIGN KEY (played_by_participant_id) REFERENCES drafts.draft_part_participants (id) ON DELETE CASCADE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    ALTER TABLE drafts.vetoes ADD CONSTRAINT fk_vetoes_draft_part_participants_issued_by_participant_id FOREIGN KEY (issued_by_participant_id) REFERENCES drafts.draft_part_participants (id) ON DELETE CASCADE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260320015514_AddCommunityLimitsAndSeriesPolicy') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260320015514_AddCommunityLimitsAndSeriesPolicy', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260322152439_Update_Media') THEN
    ALTER TABLE drafts.movies ADD igdb_id integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260322152439_Update_Media') THEN
    ALTER TABLE drafts.movies ADD media_type integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260322152439_Update_Media') THEN
    ALTER TABLE drafts.movies ADD public_id text NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260322152439_Update_Media') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260322152439_Update_Media', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260326115012_Update_ImdbId_Keys') THEN
    ALTER TABLE drafts.movies ALTER COLUMN imdb_id DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260326115012_Update_ImdbId_Keys') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260326115012_Update_ImdbId_Keys', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    ALTER TABLE drafts.vetoes ADD sub_draft_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    ALTER TABLE drafts.trivia_results ADD sub_draft_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    ALTER TABLE drafts.game_boards ALTER COLUMN draft_part_id DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    ALTER TABLE drafts.game_boards ADD sub_draft_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    ALTER TABLE drafts.draft_parts ADD sub_draft_count integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    CREATE TABLE drafts.sub_drafts (
        id uuid NOT NULL,
        public_id text NOT NULL,
        draft_part_id uuid NOT NULL,
        index integer NOT NULL,
        subject_kind integer NOT NULL,
        subject_name character varying(200) NOT NULL,
        CONSTRAINT pk_sub_drafts PRIMARY KEY (id),
        CONSTRAINT fk_sub_drafts_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    CREATE UNIQUE INDEX ix_game_boards_sub_draft_id ON drafts.game_boards (sub_draft_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    CREATE UNIQUE INDEX ix_sub_drafts_draft_part_id_index ON drafts.sub_drafts (draft_part_id, index);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    CREATE UNIQUE INDEX ix_sub_drafts_public_id ON drafts.sub_drafts (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    ALTER TABLE drafts.game_boards ADD CONSTRAINT fk_game_boards_sub_drafts_sub_draft_id FOREIGN KEY (sub_draft_id) REFERENCES drafts.sub_drafts (id) ON DELETE CASCADE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260331134530_Add_SpeedDrafts') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260331134530_Add_SpeedDrafts', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260406105411_Update_SpeedDrafts') THEN
    ALTER TABLE drafts.sub_drafts ALTER COLUMN subject_name DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260406105411_Update_SpeedDrafts') THEN
    ALTER TABLE drafts.sub_drafts ALTER COLUMN subject_kind DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260406105411_Update_SpeedDrafts') THEN
    ALTER TABLE drafts.sub_drafts ADD status integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260406105411_Update_SpeedDrafts') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260406105411_Update_SpeedDrafts', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.draft_part_prediction_rules (
        id uuid NOT NULL,
        draft_part_id uuid NOT NULL,
        prediction_mode integer NOT NULL,
        required_count integer NOT NULL DEFAULT 7,
        top_n integer,
        deadline_utc timestamp with time zone,
        created_on_utc timestamp with time zone NOT NULL,
        updated_on_utc timestamp with time zone,
        CONSTRAINT pk_draft_part_prediction_rules PRIMARY KEY (id),
        CONSTRAINT fk_draft_part_prediction_rules_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.prediction_contestants (
        id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        person_id uuid,
        display_name character varying(100) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_prediction_contestants PRIMARY KEY (id),
        CONSTRAINT fk_prediction_contestants_people_person_id FOREIGN KEY (person_id) REFERENCES drafts.people (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.prediction_seasons (
        id uuid NOT NULL,
        number integer NOT NULL,
        public_id text NOT NULL,
        starts_on date NOT NULL,
        ends_on date,
        target_points integer NOT NULL DEFAULT 100,
        is_closed boolean NOT NULL DEFAULT FALSE,
        CONSTRAINT pk_prediction_seasons PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.draft_prediction_sets (
        id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        season_id uuid NOT NULL,
        draft_part_id uuid NOT NULL,
        contestant_id uuid NOT NULL,
        submitted_by_person_id uuid,
        submitted_at_utc timestamp with time zone NOT NULL,
        source_kind integer NOT NULL,
        locked_at_utc timestamp with time zone,
        snapshot_mode integer,
        snapshot_required_count integer,
        snapshot_top_n integer,
        CONSTRAINT pk_draft_prediction_sets PRIMARY KEY (id),
        CONSTRAINT fk_draft_prediction_sets_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE RESTRICT,
        CONSTRAINT fk_draft_prediction_sets_people_submitted_by_person_id FOREIGN KEY (submitted_by_person_id) REFERENCES drafts.people (id),
        CONSTRAINT fk_draft_prediction_sets_prediction_contestants_contestant_id FOREIGN KEY (contestant_id) REFERENCES drafts.prediction_contestants (id) ON DELETE RESTRICT,
        CONSTRAINT fk_draft_prediction_sets_prediction_seasons_season_id FOREIGN KEY (season_id) REFERENCES drafts.prediction_seasons (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.prediction_carryovers (
        id uuid NOT NULL,
        season_id uuid NOT NULL,
        contestant_id uuid NOT NULL,
        points integer NOT NULL,
        kind integer NOT NULL,
        reason character varying(500),
        CONSTRAINT pk_prediction_carryovers PRIMARY KEY (id),
        CONSTRAINT fk_prediction_carryovers_prediction_contestants_contestant_id FOREIGN KEY (contestant_id) REFERENCES drafts.prediction_contestants (id) ON DELETE RESTRICT,
        CONSTRAINT fk_prediction_carryovers_prediction_seasons_season_id FOREIGN KEY (season_id) REFERENCES drafts.prediction_seasons (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.prediction_standings (
        id uuid NOT NULL,
        season_id uuid NOT NULL,
        contestant_id uuid NOT NULL,
        points integer NOT NULL,
        first_crossed_target_at_utc timestamp with time zone,
        CONSTRAINT pk_prediction_standings PRIMARY KEY (id),
        CONSTRAINT fk_prediction_standings_prediction_contestants_contestant_id FOREIGN KEY (contestant_id) REFERENCES drafts.prediction_contestants (id) ON DELETE RESTRICT,
        CONSTRAINT fk_prediction_standings_prediction_seasons_season_id FOREIGN KEY (season_id) REFERENCES drafts.prediction_seasons (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.prediction_entries (
        id uuid NOT NULL,
        set_id uuid NOT NULL,
        media_public_id character varying(19) NOT NULL,
        media_title character varying(500) NOT NULL,
        order_index integer,
        notes character varying(1000),
        CONSTRAINT pk_prediction_entries PRIMARY KEY (id),
        CONSTRAINT fk_prediction_entries_draft_prediction_sets_set_id FOREIGN KEY (set_id) REFERENCES drafts.draft_prediction_sets (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.prediction_results (
        id uuid NOT NULL,
        set_id uuid NOT NULL,
        correct_count integer NOT NULL,
        shoot_the_moon boolean NOT NULL DEFAULT FALSE,
        points_awarded integer NOT NULL,
        scored_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_prediction_results PRIMARY KEY (id),
        CONSTRAINT fk_prediction_results_draft_prediction_sets_set_id FOREIGN KEY (set_id) REFERENCES drafts.draft_prediction_sets (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE TABLE drafts.surrogate_assignments (
        id uuid NOT NULL,
        primary_set_id uuid NOT NULL,
        surrogate_set_id uuid NOT NULL,
        merge_policy integer NOT NULL,
        CONSTRAINT pk_surrogate_assignments PRIMARY KEY (id),
        CONSTRAINT fk_surrogate_assignments_draft_prediction_sets_primary_set_id FOREIGN KEY (primary_set_id) REFERENCES drafts.draft_prediction_sets (id) ON DELETE RESTRICT,
        CONSTRAINT fk_surrogate_assignments_draft_prediction_sets_surrogate_set_id FOREIGN KEY (surrogate_set_id) REFERENCES drafts.draft_prediction_sets (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ix_draft_part_prediction_rules_draft_part_id ON drafts.draft_part_prediction_rules (draft_part_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_draft_prediction_sets_draft_part_id ON drafts.draft_prediction_sets (draft_part_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ix_draft_prediction_sets_public_id ON drafts.draft_prediction_sets (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_draft_prediction_sets_season_id ON drafts.draft_prediction_sets (season_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_draft_prediction_sets_submitted_by_person_id ON drafts.draft_prediction_sets (submitted_by_person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ux_draft_prediction_sets_contestant_part ON drafts.draft_prediction_sets (contestant_id, draft_part_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_prediction_carryovers_contestant_id ON drafts.prediction_carryovers (contestant_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_prediction_carryovers_season_id ON drafts.prediction_carryovers (season_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ix_prediction_contestants_person_id ON drafts.prediction_contestants (person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ix_prediction_contestants_public_id ON drafts.prediction_contestants (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_prediction_entries_set_id ON drafts.prediction_entries (set_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ux_prediction_results_set_id ON drafts.prediction_results (set_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ix_prediction_seasons_number ON drafts.prediction_seasons (number);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ix_prediction_seasons_public_id ON drafts.prediction_seasons (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_prediction_standings_season_id ON drafts.prediction_standings (season_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE UNIQUE INDEX ux_prediction_standings_contestant_season ON drafts.prediction_standings (contestant_id, season_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_surrogate_assignments_primary_set_id ON drafts.surrogate_assignments (primary_set_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    CREATE INDEX ix_surrogate_assignments_surrogate_set_id ON drafts.surrogate_assignments (surrogate_set_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260408173043_Add_Predictions') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260408173043_Add_Predictions', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260409161113_Update_Predictions_Public_Ids') THEN
    ALTER TABLE drafts.draft_part_prediction_rules ADD public_id character varying(19) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260409161113_Update_Predictions_Public_Ids') THEN
    CREATE UNIQUE INDEX ix_draft_part_prediction_rules_public_id ON drafts.draft_part_prediction_rules (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260409161113_Update_Predictions_Public_Ids') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260409161113_Update_Predictions_Public_Ids', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260409200119_Add_Sub_DraftId_to_Picks') THEN
    DROP INDEX drafts.ix_picks_draft_part_id_play_order;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260409200119_Add_Sub_DraftId_to_Picks') THEN
    ALTER TABLE drafts.picks ADD sub_draft_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260409200119_Add_Sub_DraftId_to_Picks') THEN
    CREATE UNIQUE INDEX ix_picks_draft_part_id_play_order_standard ON drafts.picks (draft_part_id, play_order) WHERE sub_draft_id IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260409200119_Add_Sub_DraftId_to_Picks') THEN
    CREATE UNIQUE INDEX ix_picks_draft_part_id_sub_draft_id_play_order ON drafts.picks (draft_part_id, play_order, sub_draft_id) WHERE sub_draft_id IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260409200119_Add_Sub_DraftId_to_Picks') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260409200119_Add_Sub_DraftId_to_Picks', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260424123644_Add_Zoom') THEN
    ALTER TABLE drafts.draft_parts ADD zoom_session_name character varying(200);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260424123644_Add_Zoom') THEN
    CREATE TABLE drafts.draft_part_recordings (
        id uuid NOT NULL,
        public_id character varying(50) NOT NULL,
        draft_part_id uuid NOT NULL,
        zoom_session_name character varying(200) NOT NULL,
        zoom_file_id character varying(100) NOT NULL,
        file_type integer NOT NULL,
        play_url character varying(2048),
        download_url character varying(2048),
        recording_start timestamp with time zone NOT NULL,
        recording_end timestamp with time zone NOT NULL,
        file_size_bytes bigint NOT NULL,
        sequence_number integer NOT NULL,
        CONSTRAINT pk_draft_part_recordings PRIMARY KEY (id),
        CONSTRAINT fk_draft_part_recordings_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260424123644_Add_Zoom') THEN
    CREATE UNIQUE INDEX uix_draft_parts_zoom_session_name_unique ON drafts.draft_parts (zoom_session_name) WHERE zoom_session_name IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260424123644_Add_Zoom') THEN
    CREATE INDEX ix_draft_part_recordings_draft_part_id ON drafts.draft_part_recordings (draft_part_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260424123644_Add_Zoom') THEN
    CREATE UNIQUE INDEX ix_draft_part_recordings_public_id ON drafts.draft_part_recordings (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260424123644_Add_Zoom') THEN
    CREATE UNIQUE INDEX ix_draft_part_recordings_zoom_file_id ON drafts.draft_part_recordings (zoom_file_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260424123644_Add_Zoom') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260424123644_Add_Zoom', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260425114113_Add_Pick_Visibility') THEN
    ALTER TABLE drafts.picks ADD revealed_at timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260425114113_Add_Pick_Visibility') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260425114113_Add_Pick_Visibility', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515155755_Add_Person_Profile_Fields') THEN
    ALTER TABLE drafts.people ADD biography text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515155755_Add_Person_Profile_Fields') THEN
    ALTER TABLE drafts.people ADD bluesky_handle character varying(100);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515155755_Add_Person_Profile_Fields') THEN
    ALTER TABLE drafts.people ADD instagram_handle character varying(100);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515155755_Add_Person_Profile_Fields') THEN
    ALTER TABLE drafts.people ADD letterboxd_handle character varying(100);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515155755_Add_Person_Profile_Fields') THEN
    ALTER TABLE drafts.people ADD location character varying(200);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515155755_Add_Person_Profile_Fields') THEN
    ALTER TABLE drafts.people ADD twitter_handle character varying(100);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515155755_Add_Person_Profile_Fields') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260515155755_Add_Person_Profile_Fields', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515165430_Add_Person_Profile_Picture') THEN
    ALTER TABLE drafts.people ADD profile_picture_path character varying(500);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260515165430_Add_Person_Profile_Picture') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260515165430_Add_Person_Profile_Picture', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260521181001_Update_Prediction_Entries') THEN
    ALTER TABLE drafts.prediction_entries ADD is_correct boolean;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260521181001_Update_Prediction_Entries') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260521181001_Update_Prediction_Entries', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260527171724_Update_Prediction_Entry_Index') THEN
    DROP INDEX drafts.ix_prediction_entries_set_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260527171724_Update_Prediction_Entry_Index') THEN
    CREATE UNIQUE INDEX ix_prediction_entries_set_id_media_public_id ON drafts.prediction_entries (set_id, media_public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260527171724_Update_Prediction_Entry_Index') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260527171724_Update_Prediction_Entry_Index', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260529144313_Add_IsRetired_To_Host') THEN
    ALTER TABLE drafts.hosts ADD is_retired boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260529144313_Add_IsRetired_To_Host') THEN
    ALTER TABLE drafts.hosts ADD retired_at_utc timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260529144313_Add_IsRetired_To_Host') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260529144313_Add_IsRetired_To_Host', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260602104638_Add_Draft_Image_To_Draft') THEN
    ALTER TABLE drafts.drafts ADD image_path text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260602104638_Add_Draft_Image_To_Draft') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260602104638_Add_Draft_Image_To_Draft', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260604002500_Add_Community_Film_Rules') THEN
    CREATE TABLE drafts.draft_part_community_film_rules (
        id uuid NOT NULL,
        public_id text NOT NULL,
        tmdb_id integer,
        rule_kind integer NOT NULL,
        target_slot integer,
        draft_part_id uuid NOT NULL,
        id1 uuid NOT NULL,
        CONSTRAINT pk_draft_part_community_film_rules PRIMARY KEY (id),
        CONSTRAINT fk_draft_part_community_film_rules_draft_parts_draft_part_id FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260604002500_Add_Community_Film_Rules') THEN
    CREATE INDEX ix_draft_part_community_film_rules_draft_part_id ON drafts.draft_part_community_film_rules (draft_part_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260604002500_Add_Community_Film_Rules') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260604002500_Add_Community_Film_Rules', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260605114531_Add_Series_Description') THEN
    ALTER TABLE drafts.series ADD description character varying(2000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260605114531_Add_Series_Description') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260605114531_Add_Series_Description', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260608160914_Add_Draft_Part_Attendance') THEN
    CREATE TABLE drafts.draft_part_attendances (
        id uuid NOT NULL,
        public_id character varying(50) NOT NULL,
        draft_part_id uuid NOT NULL,
        person_public_id character varying(50) NOT NULL,
        status integer NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        CONSTRAINT pk_draft_part_attendances PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260608160914_Add_Draft_Part_Attendance') THEN
    CREATE UNIQUE INDEX ix_draft_part_attendances_draft_part_id_person_public_id ON drafts.draft_part_attendances (draft_part_id, person_public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260608160914_Add_Draft_Part_Attendance') THEN
    CREATE UNIQUE INDEX ix_draft_part_attendances_public_id ON drafts.draft_part_attendances (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260608160914_Add_Draft_Part_Attendance') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260608160914_Add_Draft_Part_Attendance', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260610012755_Add_Movie_Year') THEN
    ALTER TABLE drafts.movies ADD year character varying(10);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260610012755_Add_Movie_Year') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260610012755_Add_Movie_Year', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260620021116_Update_Candidate_List_Items') THEN
    ALTER TABLE drafts.candidate_list_entries ADD is_picked boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260620021116_Update_Candidate_List_Items') THEN
    ALTER TABLE drafts.candidate_list_entries ADD pick_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260620021116_Update_Candidate_List_Items') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260620021116_Update_Candidate_List_Items', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260623145621_Update_Community_Film_Rules') THEN
    ALTER TABLE drafts.draft_part_community_film_rules DROP COLUMN id1;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260623145621_Update_Community_Film_Rules') THEN
    ALTER TABLE drafts.draft_part_community_film_rules ADD was_auto_veto_fired boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260623145621_Update_Community_Film_Rules') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260623145621_Update_Community_Film_Rules', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260624002319_Update_Draft_Pools') THEN
    ALTER TABLE drafts.draft_boards ADD is_locked boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260624002319_Update_Draft_Pools') THEN
    ALTER TABLE drafts.draft_boards ADD is_pool_sourced boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260624002319_Update_Draft_Pools') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260624002319_Update_Draft_Pools', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    DROP INDEX drafts.ix_prediction_entries_set_id_media_public_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    ALTER TABLE drafts.prediction_entries ADD tmdb_id integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN

                    UPDATE drafts.prediction_entries pe
                    SET tmdb_id = m.tmdb_id
                    FROM drafts.movies m
                    WHERE m.public_id = pe.media_public_id
                      AND m.tmdb_id IS NOT NULL;
                
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN

                    DO $$
                    DECLARE
                        unmatched_count integer;
                    BEGIN
                        SELECT COUNT(*) INTO unmatched_count
                        FROM drafts.prediction_entries
                        WHERE tmdb_id IS NULL;

                        IF unmatched_count > 0 THEN
                            RAISE EXCEPTION
                                '% prediction_entries rows have no matching movie in drafts.movies by media_public_id — resolve before continuing',
                                unmatched_count;
                        END IF;
                    END $$;
                
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    ALTER TABLE drafts.prediction_entries ALTER COLUMN tmdb_id SET NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    ALTER TABLE drafts.prediction_entries DROP COLUMN media_public_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    CREATE TABLE drafts.draft_part_predictors (
        id uuid NOT NULL,
        public_id character varying(19) NOT NULL,
        draft_part_id uuid NOT NULL,
        contestant_id uuid NOT NULL,
        allowed_submitter_person_id uuid,
        CONSTRAINT pk_draft_part_predictors PRIMARY KEY (id),
        CONSTRAINT fk_draft_part_predictors_prediction_contestants_contestant_id FOREIGN KEY (contestant_id) REFERENCES drafts.prediction_contestants (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    CREATE UNIQUE INDEX ix_prediction_entries_set_id_tmdb_id ON drafts.prediction_entries (set_id, tmdb_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    CREATE INDEX ix_draft_part_predictors_contestant_id ON drafts.draft_part_predictors (contestant_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    CREATE UNIQUE INDEX ix_draft_part_predictors_draft_part_id_contestant_id ON drafts.draft_part_predictors (draft_part_id, contestant_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    CREATE UNIQUE INDEX ix_draft_part_predictors_public_id ON drafts.draft_part_predictors (public_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706013707_Update_Predictions') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260706013707_Update_Predictions', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706110114_Update_Prediction_Entry') THEN
    ALTER TABLE drafts.prediction_entries ADD media_public_id character varying(19);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706110114_Update_Prediction_Entry') THEN

                  UPDATE drafts.prediction_entries pe
                  SET media_public_id = m.public_id
                  FROM drafts.movies m
                  WHERE m.tmdb_id = pe.tmdb_id
                    AND m.public_id IS NOT NULL;
                
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260706110114_Update_Prediction_Entry') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260706110114_Update_Prediction_Entry', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260712144400_Add_Draft_Delete_Flag') THEN
    ALTER TABLE drafts.drafts ADD deleted_at_utc timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260712144400_Add_Draft_Delete_Flag') THEN
    ALTER TABLE drafts.drafts ADD is_deleted boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260712144400_Add_Draft_Delete_Flag') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260712144400_Add_Draft_Delete_Flag', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260713121408_Add_Series_Delete') THEN
    ALTER TABLE drafts.series ADD deleted_at_utc timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260713121408_Add_Series_Delete') THEN
    ALTER TABLE drafts.series ADD is_deleted boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260713121408_Add_Series_Delete') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260713121408_Add_Series_Delete', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260801220011_Update_SubDraft_GameBoard_Configuration') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260801220011_Update_SubDraft_GameBoard_Configuration', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260802185140_Add_SubjectImdbId_To_SubDrafts') THEN
    ALTER TABLE drafts.sub_drafts ADD subject_imdb_id character varying(20);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260802185140_Add_SubjectImdbId_To_SubDrafts') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260802185140_Add_SubjectImdbId_To_SubDrafts', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    DROP INDEX drafts.ix_vetoes_issued_by_participant_id_target_pick_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    DROP INDEX drafts.ix_vetoes_target_pick_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.vetoes ADD sequence integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.vetoes ADD spent_from_fungible_pool boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.veto_overrides ADD note character varying(1000);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.veto_overrides ADD spent_from_fungible_pool boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.drafts ADD fungible_token_name text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.draft_part_participants ADD awarded_fungible_tokens integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.draft_part_participants ADD fungible_tokens integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.draft_part_participants ADD fungible_tokens_rolling_in integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    ALTER TABLE drafts.draft_part_participants ADD fungible_tokens_used integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    CREATE INDEX ix_vetoes_issued_by_participant_id ON drafts.vetoes (issued_by_participant_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    CREATE UNIQUE INDEX ix_vetoes_target_pick_id_sequence ON drafts.vetoes (target_pick_id, sequence);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821113039_Add_Fungible_Tokens') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260821113039_Add_Fungible_Tokens', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821202945_Add_Fungible_Tokens_To_DraftPositions') THEN
    ALTER TABLE drafts.drafts ALTER COLUMN fungible_token_name TYPE character varying(200);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821202945_Add_Fungible_Tokens_To_DraftPositions') THEN
    ALTER TABLE drafts.draft_positions ADD has_fungible_token boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260821202945_Add_Fungible_Tokens_To_DraftPositions') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260821202945_Add_Fungible_Tokens_To_DraftPositions', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260823030302_Add_Team_Pick_Credits') THEN
    CREATE TABLE drafts.team_pick_credits (
        id uuid NOT NULL,
        target_pick_id uuid NOT NULL,
        drafter_id_value uuid NOT NULL,
        CONSTRAINT pk_team_pick_credits PRIMARY KEY (id),
        CONSTRAINT fk_team_pick_credits_picks_target_pick_id FOREIGN KEY (target_pick_id) REFERENCES drafts.picks (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260823030302_Add_Team_Pick_Credits') THEN
    CREATE UNIQUE INDEX ix_team_pick_credits_target_pick_id_drafter_id_value ON drafts.team_pick_credits (target_pick_id, drafter_id_value);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260823030302_Add_Team_Pick_Credits') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260823030302_Add_Team_Pick_Credits', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260824022003_Update_Drafter_Team_Numbers') THEN
    ALTER TABLE drafts.drafter_teams DROP COLUMN number_of_drafters;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260824022003_Update_Drafter_Team_Numbers') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260824022003_Update_Drafter_Team_Numbers', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    ALTER TABLE drafts.picks ADD reveal_authorized_participant_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    ALTER TABLE drafts.picks ADD reveal_authorized_participant_id_value uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    ALTER TABLE drafts.picks ADD reveal_authorized_participant_kind_value integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    ALTER TABLE drafts.drafts ADD is_hostless boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    ALTER TABLE drafts.draft_parts ADD is_hostless boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    CREATE TABLE drafts.draft_part_boosters_champion_assignments (
        id uuid NOT NULL,
        public_id text NOT NULL,
        assigned_drafter_id_value uuid NOT NULL,
        tmdb_id integer,
        draft_part_id uuid NOT NULL,
        CONSTRAINT pk_draft_part_boosters_champion_assignments PRIMARY KEY (id),
        CONSTRAINT fk_draft_part_boosters_champion_assignments_draft_parts_draft_ FOREIGN KEY (draft_part_id) REFERENCES drafts.draft_parts (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    CREATE INDEX ix_picks_reveal_authorized_participant_id ON drafts.picks (reveal_authorized_participant_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    CREATE INDEX ix_draft_part_boosters_champion_assignments_draft_part_id ON drafts.draft_part_boosters_champion_assignments (draft_part_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    ALTER TABLE drafts.picks ADD CONSTRAINT fk_picks_draft_part_participants_reveal_authorized_participant FOREIGN KEY (reveal_authorized_participant_id) REFERENCES drafts.draft_part_participants (id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260825113328_Add_Boosters_Champion') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260825113328_Add_Boosters_Champion', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260827162131_Update_Fungible_Token') THEN
    ALTER TABLE drafts.draft_positions RENAME COLUMN has_fungible_token TO has_bonus_fungible_token;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260827162131_Update_Fungible_Token') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260827162131_Update_Fungible_Token', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260829022140_Add_TmdbTvSeries_Episodes') THEN
    ALTER TABLE drafts.movies ADD episode_number integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260829022140_Add_TmdbTvSeries_Episodes') THEN
    ALTER TABLE drafts.movies ADD season_number integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260829022140_Add_TmdbTvSeries_Episodes') THEN
    ALTER TABLE drafts.movies ADD tv_series_title character varying(200);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260829022140_Add_TmdbTvSeries_Episodes') THEN
    ALTER TABLE drafts.movies ADD tv_series_tmdb_id integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260829022140_Add_TmdbTvSeries_Episodes') THEN
    ALTER TABLE drafts.drafts ADD restricted_tv_series_tmdb_id integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260829022140_Add_TmdbTvSeries_Episodes') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260829022140_Add_TmdbTvSeries_Episodes', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260830124116_Update_Tv_Series') THEN
    ALTER TABLE drafts.drafts ADD restricted_tv_series_title character varying(200);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260830124116_Update_Tv_Series') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260830124116_Update_Tv_Series', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260910183744_Refactor_Movie_Configuration') THEN
    DROP INDEX drafts.ix_movies_tmdb_id;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260910183744_Refactor_Movie_Configuration') THEN
    CREATE UNIQUE INDEX ix_movies_tmdb_id_media_type ON drafts.movies (tmdb_id, media_type) WHERE tmdb_id IS NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20260910183744_Refactor_Movie_Configuration') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20260910183744_Refactor_Movie_Configuration', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261001141927_Add_Wiki_Export_Permission') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261001141927_Add_Wiki_Export_Permission', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261023173827_Add_Draft_Release_Links') THEN
    CREATE TABLE drafts.draft_release_links (
        part_id uuid NOT NULL,
        release_channel integer NOT NULL,
        platform integer NOT NULL,
        url character varying(500),
        status integer NOT NULL,
        next_check_at_utc timestamp with time zone,
        attempts integer NOT NULL,
        updated_on_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_draft_release_links PRIMARY KEY (part_id, release_channel, platform),
        CONSTRAINT fk_draft_release_links_draft_releases_part_id_release_channel FOREIGN KEY (part_id, release_channel) REFERENCES drafts.draft_releases (part_id, release_channel) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261023173827_Add_Draft_Release_Links') THEN
    CREATE INDEX ix_draft_release_links_status_next_check_at_utc ON drafts.draft_release_links (status, next_check_at_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261023173827_Add_Draft_Release_Links') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261023173827_Add_Draft_Release_Links', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261126155836_Add_Phantom_Participant') THEN
    ALTER TABLE drafts.draft_part_participants ADD is_phantom boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261126155836_Add_Phantom_Participant') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261126155836_Add_Phantom_Participant', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261212205215_Add_Description_To_Campaigns') THEN
    ALTER TABLE drafts.campaigns ADD description character varying(1000) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261212205215_Add_Description_To_Campaigns') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261212205215_Add_Description_To_Campaigns', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261212213058_Update_Campaign_Description') THEN
    ALTER TABLE drafts.campaigns ALTER COLUMN description DROP NOT NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261212213058_Update_Campaign_Description') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261212213058_Update_Campaign_Description', '10.0.16');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261227142850_Add_Sub_Draft_Drafters') THEN
    ALTER TABLE drafts.sub_drafts ADD drafter_one_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261227142850_Add_Sub_Draft_Drafters') THEN
    ALTER TABLE drafts.sub_drafts ADD drafter_two_id uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM drafts."__EFMigrationsHistory" WHERE "migration_id" = '20261227142850_Add_Sub_Draft_Drafters') THEN
    INSERT INTO drafts."__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261227142850_Add_Sub_Draft_Drafters', '10.0.16');
    END IF;
END $EF$;
COMMIT;

