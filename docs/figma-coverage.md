# Figma screen map

All 176 screen frames inside the [SocialStreak reminder section](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=405-39404) are listed here. Desktop and mobile frames use the same responsive route or component. The Foundations and components section supplies shared visual assets and tokens.

Desktop is 1440 px, mobile is 390 px, and the landing tablet reference is 768 px. App routes require a demo sign-in. IDs such as `mika` refer to the seeded demo profile’s streaks.

## Landing page

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Landing | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-20223) · [Tablet](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-20471) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-20717) | `/` |

## Authentication

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Sign up | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-20930) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-20947) | `/auth/sign-up` |
| Sign in | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-20963) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-20979) | `/auth/sign-in` |
| Verify email | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-20994) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21008) | Submit Create my account on `/auth/sign-up`. |
| Forgot password | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21021) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21033) | `/auth/forgot` |
| Reset email sent | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21044) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21059) | Submit the email on `/auth/forgot`. |
| New password | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21073) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21088) | Choose Open reset link on `/auth/reset-sent`. |
| Password updated | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21102) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21114) | Submit matching sample passwords on `/auth/reset`. |
| Sign in error | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21125) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21142) | Submit the sample email with an incorrect password. |
| Expired reset link | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21158) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21171) | `/auth/reset?link=expired` |
| Verification resent | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21183) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21196) | Choose Resend verification on `/auth/verify`. |

## App / Dashboard and onboarding

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Today | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21209) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21369) | `/app` after demo sign-in. |
| Check-in complete | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21470) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21635) | Choose Done on Today. The confirmation includes Undo. |
| All streaks | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21730) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21849) | `/app/streaks` |
| Filtered streaks | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21915) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-21988) | `/app/streaks?platform=Snapchat` or a platform filter. |
| Welcome | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22033) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22064) | Open the verification link after demo sign-up. |
| Empty dashboard | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22095) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22158) | Choose Go to dashboard from welcome with fresh onboarding data. |
| Dashboard loading | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22193) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22273) | Open `/app`. The skeleton appears during browser storage initialization. |
| Dashboard error | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22323) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22367) | Open `/app` with browser storage access disabled. Restore access and choose Try again. |

## App / Streak details

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Streak detail | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22403) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22499) | `/app/streaks/mika` |
| TikTok streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22563) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22659) | `/app/streaks/jules` |
| Duolingo streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22723) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22819) | `/app/streaks/spanish` |
| BeReal streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22883) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-22979) | `/app/streaks/lea` |

## App / Add and edit streaks

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Add streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23044) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23128) | `/app/streaks/new` |
| Pick platform | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23182) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23266) | Choose Platform in Add streak, or open `/app/streaks/new?pick=true`. |
| Add streak filled | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23324) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23408) | Select Snapchat and enter Ari Cruz and 17 in Add streak. |
| Add streak error | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23462) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23547) | Submit Add streak with fields missing or an invalid count. |
| Streak added | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23602) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23649) | Submit a valid form. The receipt opens at `/app/streaks/{id}/added`. |
| Edit streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23687) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23771) | `/app/streaks/mika/edit` or Edit on a streak. |
| First streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23825) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23909) | `/app/streaks/new?first=true` |
| Pick first platform | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-23963) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24047) | `/app/streaks/new?first=true&pick=true` |
| First streak filled | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24105) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24189) | Select Snapchat, then enter Ari Cruz and 17 in the first-streak form. |
| Streak checked in | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24243) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24290) | Choose Done on a streak detail. The receipt opens at `/app/streaks/{id}/checked-in`. |
| Add TikTok streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24328) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24412) | `/app/streaks/new?platform=TikTok` |
| Add BeReal streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24466) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24550) | `/app/streaks/new?platform=BeReal` |
| Add Duolingo streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24604) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24688) | `/app/streaks/new?platform=Duolingo` |
| First TikTok streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24742) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24826) | `/app/streaks/new?first=true&platform=TikTok` |
| First BeReal streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24880) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-24964) | `/app/streaks/new?first=true&platform=BeReal` |
| First Duolingo streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25018) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25102) | `/app/streaks/new?first=true&platform=Duolingo` |
| Add Instagram streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25156) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25240) | `/app/streaks/new?platform=Instagram` |
| First Instagram streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25294) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25378) | `/app/streaks/new?first=true&platform=Instagram` |

## App / Alerts and settings

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Alerts | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25433) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25513) | `/app/alerts` with upcoming check-ins. |
| Alerts empty | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25579) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25623) | `/app/alerts` with fresh onboarding data or every streak checked in. |
| Reminder preferences | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25658) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25740) | `/app/reminders` |
| Reminders saved | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25800) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25887) | Choose Save preferences on `/app/reminders`. |
| Reminder setup | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-25952) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26005) | `/app/reminders/delivery` |
| Reminder permission | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26048) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26093) | `/app/reminders/delivery/permission` |
| Notifications blocked | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26129) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26183) | Choose Block in the permission step or deny the browser prompt. |
| Settings | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26226) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26308) | `/app/settings` |
| Profile | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26378) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26450) | `/app/settings/profile` |
| Time zone | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26489) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26557) | `/app/settings/time-zone` |
| Sign out | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26605) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26650) | `/app/settings/sign-out` |

## App / Freeze and restore

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Freeze log | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26687) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26776) | `/app/freeze` |
| Record event | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26846) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26922) | `/app/freeze/event` |
| Log a freeze | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-26974) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27050) | `/app/freeze/event?streak=spanish` with Freeze selected. |
| Log a restore | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27102) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27178) | `/app/freeze/event?streak=spanish&kind=restore` |
| Freeze recorded | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27230) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27331) | Choose Record freeze with a positive freeze balance. |
| Restore recorded | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27402) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27503) | Choose Record restore with a positive restore balance. |
| Freeze history | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27574) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27651) | `/app/freeze/history` |
| Freeze balances | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27701) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27765) | `/app/freeze/balance/spanish` |
| Balance Snapchat | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27820) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27878) | `/app/freeze/balance/mika` |
| Balance TikTok | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27927) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-27982) | `/app/freeze/balance/jules` |
| Balance BeReal | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28022) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28077) | `/app/freeze/balance/lea` |
| Freeze log empty | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28117) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28161) | `/app/freeze` with fresh onboarding data. |
| Expired streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28196) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28261) | `/app/freeze/streak/spanish?event=sample-expired` or View recovery options on a streak whose deadline passed. |
| Frozen streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28302) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28367) | `/app/freeze/streak/spanish?event=sample-freeze` or open a recorded freeze in History. |

## Prototype views

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Landing menu | [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28409) | `/menu` or the menu button on the mobile landing. |
| Landing preview | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28423) · [Tablet](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28672) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-28919) | Scroll the interactive landing at `/`. |
| Tagline reveal | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29132) · [Tablet](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29163) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29194) | Scroll to Little rituals add up on `/`. |

## App / Notification and event choices

| Figma state | Frames | Blazor route or action |
| --- | --- | --- |
| Urgent timing | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29231) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29295) | `/app/reminders/timing/urgent` |
| Due soon timing | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29339) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29403) | `/app/reminders/timing/soon` |
| Early reminder timing | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29447) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29511) | `/app/reminders/timing/early` |
| Urgent 30 minutes before | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29555) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29634) | Choose 30 minutes before in `/app/reminders/timing/urgent` and return to preferences. |
| Urgent 2 hours before | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29691) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29770) | Choose 2 hours before in `/app/reminders/timing/urgent` and return to preferences. |
| Due soon 3 hours before | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29827) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29906) | Choose 3 hours before in `/app/reminders/timing/soon` and return to preferences. |
| Due soon 6 hours before | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-29963) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30042) | Choose 6 hours before in `/app/reminders/timing/soon` and return to preferences. |
| Early reminder 8 hours before | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30099) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30178) | Choose 8 hours before in `/app/reminders/timing/early` and return to preferences. |
| Early reminder 18 hours before | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30235) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30314) | Choose 18 hours before in `/app/reminders/timing/early` and return to preferences. |
| Early reminder enabled | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30371) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30450) | Toggle Early reminder in `/app/reminders`. |
| Choose event streak | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30507) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30572) | Choose Streak in the form, or open `/app/freeze/event?chooseStreak=true`. |
| Record event for Snapchat | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30628) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30705) | `/app/freeze/event?streak=mika` |
| Record event for TikTok | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30758) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30835) | `/app/freeze/event?streak=jules` |
| Record event for BeReal | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30888) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-30965) | `/app/freeze/event?streak=lea` |
| Log a restore for Snapchat | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-31018) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-31095) | `/app/freeze/event?streak=mika&kind=restore` |
| Log a restore for TikTok | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-31148) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-31225) | `/app/freeze/event?streak=jules&kind=restore` |
| Log a restore for BeReal | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-31278) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-31355) | `/app/freeze/event?streak=lea&kind=restore` |
| Event recorded for Snapchat | [Desktop](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-31408) · [Mobile](https://www.figma.com/design/1Sc5tqlJG0mHiob0yNtvri/Full-app-design?node-id=404-31455) | Record a freeze for Mika Santos with a positive balance. |

