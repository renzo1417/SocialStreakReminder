# Social Streak Reminder

A .NET 10 Blazor Web App for manually tracking daily streaks across Snapchat, TikTok, Instagram, BeReal, and Duolingo. Built with Tailwind CSS, it helps you log check-ins, manage streak freezes and recoveries, and stay on top of reminders in one place.

[Open the live app on Render](https://socialstreakreminder.onrender.com/)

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

1. For a new Supabase project, open **SQL Editor** and run [`supabase/schema.sql`](supabase/schema.sql) to create the tables, triggers, and Row Level Security policies.
2. Run the [atomic check-in migration](supabase/migrations/20261207000000_atomic_streak_check_ins.sql) in **SQL Editor** before deploying the app. Existing projects with the four tables can start with this step.
3. In Supabase **Authentication → URL Configuration**, add `http://localhost:5091/**` for local development. For Render, add `https://socialstreakreminder.onrender.com/auth/callback` and `https://socialstreakreminder.onrender.com/auth/reset` to **Redirect URLs**.
4. Add your Supabase URL and publishable key in gitignored `appsettings.Local.json`:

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
