# Group One Project

## Team Members
- Contributor 1 - Contributor 1
- er1c84 - er1c84
- Contributor 2 - Contributor 2
- Contributor 3 - Contributor 3

## Problem Statement
Create a campus achievement system to motivate students to participate in on-campus activities. 

The Campus Achievement System will help students track participation throughout the campus. It will help campus organizations record or verify student participation and manage activities that count towards achievements. Activities or achievements can be assigned a point value that is rewarded to students for completing/attending said events. Points can be redeemed for campus-related rewards. 

## Run the dashboard locally

On Windows or macOS, start with Node.js and npm plus the .NET 8 SDK. See [requirements.txt](requirements.txt) for supported versions. From the folder containing `GroupOneProject.sln`, run:

```sh
node start.mjs
```

The launcher restores the backend and frontend packages, starts the API, and then starts the dashboard. Open the **Local** address printed by Vite. Keep the terminal open while using the app. Press **Ctrl+C** to stop both servers.

| Account email | Available actions |
| --- | --- |
| `john@example.com` or `jane@example.com` | Register for events, view earned points and activity history, and claim rewards. New students can register with a university email. |
| `volunteers-admin@example.com` | Manage the organization's events and activities, record attendance, and manage the shared reward catalog as the UNCC Volunteers admin. |
| `career-member@example.com` | Manage activities and record attendance for the second organization's events. |

Students and regular organization members can sign in with their email. Organization admins use their email and password. Data and sessions reset when the API restarts. The shared reward catalog starts empty. To demonstrate a claim, Alex can add a reward and record an activity for the student. Claims deduct points and stock after the configured mail server accepts the confirmation. Supply the existing `Email` settings (Host, Port, Sender, Username, Password) through local configuration or .NET user secrets for live delivery.
