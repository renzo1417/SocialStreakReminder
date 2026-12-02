# Social Streak Reminder

A .NET 10 Blazor Web App for manually tracking daily streaks across Snapchat, TikTok, Instagram, BeReal, and Duolingo. Built with Tailwind CSS, it helps you log check-ins, manage streak freezes and recoveries, and stay on top of reminders in one place.

## Features

- Track daily streaks across multiple social and habit platforms
- Log check-ins, streak freezes, and streak recoveries
- View upcoming reminders and in-app alerts (with optional browser notifications)
- Database-ready authentication and persistence layer (`IAuthService` and `IStreakRepository`) prepared for Supabase

## Tech Stack

- **.NET 10** (Blazor Web App)
- **Tailwind CSS v4**
- **JavaScript** (Browser Web Notifications worker)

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

## Backend Status

All hardcoded demo data, sample credentials, and browser `localStorage` persistence have been removed. Authentication and data persistence are abstracted behind `IAuthService` and `IStreakRepository` and are ready to be wired to Supabase.
