# Campus Participation and Rewards

A team course project built with ASP.NET Core and React. Students can browse campus events, sign up, and track activity and points. Organization admins can manage events, record attendance, and maintain the rewards catalog.

## My contributions

I built and integrated the dashboard, implemented student registration using Chain of Responsibility and event signup with duplicate checks, and contributed to the calendar and organization directory. I also added a one-command launcher for the backend and frontend.

## Run locally

Install Node.js with npm and the .NET 8 SDK. [See requirements.txt](requirements.txt) for supported versions.

From the repository root, run:

```sh
node start.mjs
```

Open the local URL printed by Vite. On the sign-in page, use either of the student demo shortcuts or enter `jane@example.com` with the password field blank.

### Organization demo accounts

Choose a password for this local checkout. Set it through .NET user secrets before starting the app:

```sh
dotnet user-secrets set "Demo:OrganizationPassword" "<your-local-demo-password>" --project GroupOneProject/GroupOneProject.csproj
```

Restart the app and sign in with the password you chose and one of these addresses:

| Organization | Admin sign-in |
| --- | --- |
| UNCC Volunteers | `volunteers-admin@example.com` |
| Career Development | `career.admin@example.com` |
| Chess Club | `checkmate@example.com` |
| Code Eight | `programming@example.com` |

The app stores demo data in memory. Reward confirmation emails require a locally configured SMTP service. Set `Email:Host`, `Email:Port`, `Email:Sender`, `Email:Username`, and `Email:Password` through .NET user secrets if you want to enable email delivery.

## About this copy

This portfolio copy preserves the team's development history with private information removed. Commit IDs differ from the class repository's IDs.
