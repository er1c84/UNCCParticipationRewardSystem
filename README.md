# Group One Project

## Team Members
- Contributor 1 - Contributor 1
- er1c84 - er1c84
- Contributor 2 - Contributor 2
- Contributor 3 - Contributor 3

## Problem Statement
Create a campus achievement system to motivate students to participate in on-campus activities. 

The Campus Achievement System will help students track participation throughout the campus. It will help campus organizations record or verify student participation and manage activities that count towards achievements. Activities or achievements can be assigned a point value that is rewarded to students for completing/attending said events. Points can be redeemed for campus-related rewards. 

## Dependencies: run each command in RiderProjects\GroupOneProject\GroupOneProject\GroupOneProject>

dotnet add package MailKit --version 5.0.0

dotnet add package Microsoft.Extensions.Configuration

dotnet add package Microsoft.Extensions.Configuration.Json

dotnet restore

dotnet build

## Run the dashboard locally

From the folder containing the solution, start the .NET 8 API.

```sh
dotnet run --project GroupOneProject/GroupOneProject.csproj -- --urls http://127.0.0.1:5000
```

Open a second terminal at the solution folder and start the React frontend.

```sh
cd GroupOneProject/Frontend/frontend
npm ci
npm run dev
```

Open the local address printed by Vite. It forwards requests to the API on port 5000. To use another API address, set `CAMPUS_API_URL` before starting Vite.

| Demo account | Available actions |
| --- | --- |
| `john@example.com` or `jane@example.com` | Register for events, view earned points and activity history, and claim rewards. New students can register with a university email. |
| `volunteers-admin@example.com` | Manage the organization's events and activities, record attendance, and manage the shared reward catalog as the demo organization admin. |
| `career-member@example.com` | Manage activities and record attendance for the second organization's events. |

Accounts use the existing email-only demo sign-in. Data and sessions reset when the API restarts. The shared reward catalog starts empty. To demonstrate a claim, Alex can add a reward and record an activity for the student. Claims deduct points and stock after the configured mail server accepts the confirmation. Supply the existing `Email` settings (Host, Port, Sender, Username, Password) through local configuration or .NET user secrets for live delivery.
