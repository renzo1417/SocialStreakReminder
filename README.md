# Social Streak Reminder

A .NET 10 Blazor Web App for manually tracking Snapchat, TikTok, Instagram, BeReal, and Duolingo streaks. The landing page, demo authentication, and app screens are based on the [SocialStreak reminder section of Figma Page 2](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=405-39404).

## Run on Windows

Install the .NET 10 SDK and Node.js 22 or later, then run these commands from this folder.

```powershell
npm.cmd ci
npm.cmd run css:build
dotnet build
dotnet run --launch-profile http
```

Open [localhost:5091](http://localhost:5091). Use `npm.cmd run css:watch` and `dotnet watch` in separate terminals when working on the UI.

## Demo accounts and data

Sign in with `mika@example.com` and `StreakDemo123!` for seeded streaks. To try first-run onboarding, create a demo account using an example address and open the verification link shown on the page. Password verification and recovery are demo interactions. Use sample passwords.

Streaks, activity, and settings persist in the current browser. The sample and onboarding profiles have separate data. A private window starts with fresh demo data. Check in after completing the activity in the original app. Freeze and restore actions record what already happened there.

Reminder timing works while an app tab is running. The Alerts page works with browser notifications disabled. Optional browser notifications require browser support and permission. Use localhost or HTTPS to test delivery.

## Design coverage

The [Figma screen map](docs/figma-coverage.md) identifies each frame and how to reach it. The desktop app and auth references use 1440 px, and mobile uses 390 px. The landing page also has a 768 px tablet reference.

Tailwind compiles from `Styles/site.css` into `wwwroot/app.css`. The original mascot, platform logos, icons, and supporting artwork are stored under `wwwroot/assets`. Typography uses SF Pro Rounded or the platform’s rounded system font where available, with the bundled, OFL-licensed Nunito fallback.
