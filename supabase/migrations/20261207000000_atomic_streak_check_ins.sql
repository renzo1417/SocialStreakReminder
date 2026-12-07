begin;

create or replace function public.record_streak_check_in(
    p_streak_id text,
    p_check_in_id text,
    p_at_utc timestamptz,
    p_deadline_utc timestamptz,
    p_previous_count integer,
    p_previous_deadline_utc timestamptz,
    p_previous_last_check_in_utc timestamptz,
    p_previous_frozen_until_utc timestamptz,
    p_previous_rule text
)
returns void
language plpgsql
security invoker
set search_path = ''
as $$
declare
    owner_id uuid := auth.uid();
    updated_count integer;
begin
    update public.streaks as s
    set count = s.count + 1,
        deadline_utc = p_deadline_utc,
        last_check_in_utc = p_at_utc,
        frozen_until_utc = null
    where s.id = p_streak_id
      and s.user_id = owner_id
      and s.count = p_previous_count
      and s.count < 2147483647
      and s.deadline_utc = p_previous_deadline_utc
      and s.deadline_utc > p_at_utc
      and s.last_check_in_utc is not distinct from p_previous_last_check_in_utc
      and s.frozen_until_utc is not distinct from p_previous_frozen_until_utc
      and s.rule = p_previous_rule
    returning s.count into updated_count;

    if not found then
        raise exception 'This streak has changed. Refresh and try again.';
    end if;

    insert into public.check_ins (
        id, user_id, streak_id, at_utc, count, previous_count, previous_deadline_utc,
        previous_last_check_in_utc, previous_frozen_until_utc, previous_rule
    ) values (
        p_check_in_id, owner_id, p_streak_id, p_at_utc, updated_count, p_previous_count,
        p_previous_deadline_utc, p_previous_last_check_in_utc, p_previous_frozen_until_utc, p_previous_rule
    );
end;
$$;

create or replace function public.undo_streak_check_in(
    p_streak_id text,
    p_check_in_id text,
    p_expected_deadline_utc timestamptz,
    p_expected_frozen_until_utc timestamptz
)
returns void
language plpgsql
security invoker
set search_path = ''
as $$
declare
    owner_id uuid := auth.uid();
begin
    update public.streaks as s
    set count = c.previous_count,
        deadline_utc = c.previous_deadline_utc,
        last_check_in_utc = c.previous_last_check_in_utc,
        frozen_until_utc = c.previous_frozen_until_utc
    from public.check_ins as c
    where s.id = p_streak_id
      and s.user_id = owner_id
      and c.id = p_check_in_id
      and c.user_id = owner_id
      and c.streak_id = s.id
      and c.previous_count is not null
      and c.previous_deadline_utc is not null
      and s.last_check_in_utc = c.at_utc
      and s.count = c.count
      and s.rule = c.previous_rule
      and s.deadline_utc = p_expected_deadline_utc
      and s.frozen_until_utc is not distinct from p_expected_frozen_until_utc
      and not exists (
          select 1 from public.recovery_events as r
          where r.user_id = owner_id and r.streak_id = s.id and r.at_utc >= c.at_utc
      );

    if not found then
        raise exception 'This check-in can’t be undone because the streak has changed.';
    end if;

    delete from public.check_ins
    where id = p_check_in_id and user_id = owner_id and streak_id = p_streak_id;

    if not found then
        raise exception 'This check-in can’t be undone because its history has changed.';
    end if;
end;
$$;

revoke execute on function public.record_streak_check_in(text, text, timestamptz, timestamptz, integer, timestamptz, timestamptz, timestamptz, text) from public, anon;
grant execute on function public.record_streak_check_in(text, text, timestamptz, timestamptz, integer, timestamptz, timestamptz, timestamptz, text) to authenticated;

revoke execute on function public.undo_streak_check_in(text, text, timestamptz, timestamptz) from public, anon;
grant execute on function public.undo_streak_check_in(text, text, timestamptz, timestamptz) to authenticated;

notify pgrst, 'reload schema';

commit;
