# Social Streak Reminder

A .NET 10 Blazor Web App for manually tracking daily streaks across Snapchat, TikTok, Instagram, BeReal, and Duolingo. Built with Tailwind CSS, it helps you log check-ins, manage streak freezes and recoveries, and stay on top of reminders in one place.

## Features

- Track daily streaks across multiple social and habit platforms
- Log check-ins, streak freezes, and streak recoveries
- View upcoming reminders and in-app alerts (with optional browser notifications)
- Demo authentication and onboarding flow with browser-persisted state

## Tech Stack

- **.NET 10** (Blazor Web App)
- **Tailwind CSS v4**
- **JavaScript** (local persistence & browser notification worker)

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

## Demo Login

- **Email:** `mika@example.com`
- **Password:** `StreakDemo123!`

You can also create a new demo account to try the onboarding flow. All data is stored locally in your browser.
