-- Social Streak Reminder - Supabase Postgres Schema & RLS Policies
-- Run this once in your Supabase project's SQL Editor.

create table if not exists public.profiles (
    id uuid primary key references auth.users(id) on delete cascade,
    profile_name text not null default '',
    email text not null default '',
    time_zone_id text not null default 'UTC',
    urgent_minutes integer not null default 60 check (urgent_minutes > 0),
    due_soon_minutes integer not null default 240 check (due_soon_minutes > 0),
    early_minutes integer not null default 720 check (early_minutes > 0),
    urgent_enabled boolean not null default true,
    due_soon_enabled boolean not null default true,
    early_enabled boolean not null default false,
    browser_notifications_enabled boolean not null default false,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now()
);

create table if not exists public.streaks (
    id text primary key,
    user_id uuid not null references auth.users(id) on delete cascade,
    name text not null check (char_length(trim(name)) > 0),
    platform text not null check (platform in ('Snapchat', 'TikTok', 'Instagram', 'BeReal', 'Duolingo')),
    count integer not null default 0 check (count >= 0),
    rule text not null default 'Midnight' check (rule in ('Midnight', 'Rolling')),
    deadline_utc timestamptz not null,
    last_check_in_utc timestamptz null,
    frozen_until_utc timestamptz null,
    freezes integer not null default 0 check (freezes >= 0),
    restores integer not null default 0 check (restores >= 0),
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now()
);

create index if not exists idx_streaks_user_deadline
    on public.streaks (user_id, deadline_utc);

create table if not exists public.check_ins (
    id text primary key,
    user_id uuid not null references auth.users(id) on delete cascade,
    streak_id text not null references public.streaks(id) on delete cascade,
    at_utc timestamptz not null,
    count integer not null check (count >= 0),
    previous_count integer null,
    previous_deadline_utc timestamptz null,
    previous_last_check_in_utc timestamptz null,
    previous_frozen_until_utc timestamptz null,
    previous_rule text null check (previous_rule is null or previous_rule in ('Midnight', 'Rolling'))
);

create index if not exists idx_check_ins_user_streak_at
    on public.check_ins (user_id, streak_id, at_utc desc);

create table if not exists public.recovery_events (
    id text primary key,
    user_id uuid not null references auth.users(id) on delete cascade,
    streak_id text not null references public.streaks(id) on delete cascade,
    kind text not null check (kind in ('Freeze', 'Restore', 'Expired')),
    at_utc timestamptz not null,
    remaining integer not null default 0 check (remaining >= 0)
);

create index if not exists idx_recovery_events_user_at
    on public.recovery_events (user_id, at_utc desc);

create or replace function public.set_updated_at()
returns trigger
language plpgsql
as $$
begin
    new.updated_at = now();
    return new;
end;
$$;

drop trigger if exists trg_profiles_updated_at on public.profiles;
create trigger trg_profiles_updated_at
    before update on public.profiles
    for each row
    execute function public.set_updated_at();

drop trigger if exists trg_streaks_updated_at on public.streaks;
create trigger trg_streaks_updated_at
    before update on public.streaks
    for each row
    execute function public.set_updated_at();

create or replace function public.handle_new_user()
returns trigger
language plpgsql
security definer
set search_path = public
as $$
begin
    insert into public.profiles (id, profile_name, email)
    values (
        new.id,
        coalesce(nullif(trim(new.raw_user_meta_data ->> 'full_name'), ''), ''),
        coalesce(new.email, '')
    )
    on conflict (id) do nothing;
    return new;
end;
$$;

drop trigger if exists on_auth_user_created on auth.users;
create trigger on_auth_user_created
    after insert on auth.users
    for each row
    execute function public.handle_new_user();

alter table public.profiles enable row level security;
alter table public.streaks enable row level security;
alter table public.check_ins enable row level security;
alter table public.recovery_events enable row level security;

-- Profiles RLS
drop policy if exists "profiles_select_own" on public.profiles;
create policy "profiles_select_own" on public.profiles
    for select using (auth.uid() = id);

drop policy if exists "profiles_insert_own" on public.profiles;
create policy "profiles_insert_own" on public.profiles
    for insert with check (auth.uid() = id);

drop policy if exists "profiles_update_own" on public.profiles;
create policy "profiles_update_own" on public.profiles
    for update using (auth.uid() = id) with check (auth.uid() = id);

drop policy if exists "profiles_delete_own" on public.profiles;
create policy "profiles_delete_own" on public.profiles
    for delete using (auth.uid() = id);

-- Streaks RLS
drop policy if exists "streaks_select_own" on public.streaks;
create policy "streaks_select_own" on public.streaks
    for select using (auth.uid() = user_id);

drop policy if exists "streaks_insert_own" on public.streaks;
create policy "streaks_insert_own" on public.streaks
    for insert with check (auth.uid() = user_id);

drop policy if exists "streaks_update_own" on public.streaks;
create policy "streaks_update_own" on public.streaks
    for update using (auth.uid() = user_id) with check (auth.uid() = user_id);

drop policy if exists "streaks_delete_own" on public.streaks;
create policy "streaks_delete_own" on public.streaks
    for delete using (auth.uid() = user_id);

-- Check-ins RLS
drop policy if exists "check_ins_select_own" on public.check_ins;
create policy "check_ins_select_own" on public.check_ins
    for select using (auth.uid() = user_id);

drop policy if exists "check_ins_insert_own" on public.check_ins;
create policy "check_ins_insert_own" on public.check_ins
    for insert with check (auth.uid() = user_id);

drop policy if exists "check_ins_update_own" on public.check_ins;
create policy "check_ins_update_own" on public.check_ins
    for update using (auth.uid() = user_id) with check (auth.uid() = user_id);

drop policy if exists "check_ins_delete_own" on public.check_ins;
create policy "check_ins_delete_own" on public.check_ins
    for delete using (auth.uid() = user_id);

-- Recovery events RLS
drop policy if exists "recovery_events_select_own" on public.recovery_events;
create policy "recovery_events_select_own" on public.recovery_events
    for select using (auth.uid() = user_id);

drop policy if exists "recovery_events_insert_own" on public.recovery_events;
create policy "recovery_events_insert_own" on public.recovery_events
    for insert with check (auth.uid() = user_id);

drop policy if exists "recovery_events_update_own" on public.recovery_events;
create policy "recovery_events_update_own" on public.recovery_events
    for update using (auth.uid() = user_id) with check (auth.uid() = user_id);

drop policy if exists "recovery_events_delete_own" on public.recovery_events;
create policy "recovery_events_delete_own" on public.recovery_events
    for delete using (auth.uid() = user_id);
