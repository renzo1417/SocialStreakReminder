# Social Streak Reminder

A .NET 10 Blazor Web App for manually tracking daily streaks across Snapchat, TikTok, Instagram, BeReal, and Duolingo. Built with Tailwind CSS, it helps you log check-ins, manage streak freezes and recoveries, and stay on top of reminders in one place.

## Features

- Track daily streaks across multiple social and habit platforms
- Log check-ins, streak freezes, and streak recoveries
- View upcoming reminders and in-app alerts (with optional browser notifications)
- Supabase Auth and Postgres persistence with Row Level Security (`auth.uid()`)

## Tech Stack

- **.NET 10** (Blazor Web App)
- **Supabase** (Auth & Postgres REST API)
- **Tailwind CSS v4**
- **JavaScript** (Browser Web Notifications worker & auth callback helper)

## Supabase Setup

1. Open your Supabase project's **SQL Editor** and run [`supabase/schema.sql`](supabase/schema.sql) to create the `profiles`, `streaks`, `check_ins`, and `recovery_events` tables, triggers, and Row Level Security policies.
2. In Supabase **Authentication -> URL Configuration**, add `http://localhost:5091/**` (and your production URL) to **Redirect URLs**.
3. Add your Supabase URL and publishable key in gitignored `appsettings.Local.json`:

```json
{
  "Supabase": {
    "Url": "https://your-project.supabase.co",
    "PublishableKey": "sb_publishable_..."
  }
}
```

Or pass `NEXT_PUBLIC_SUPABASE_URL` and `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY` as environment variables.

## Getting Started

Make sure you have the **.NET 10 SDK** and **Node.js 22+** installed, then run:

```powershell
npm ci
npm run css:build
dotnet build
dotnet run --launch-profile http
```

Open `http://localhost:5091` in your browser.

For active UI development, run `npm run css:watch` and `dotnet watch` in separate terminals.
