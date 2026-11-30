
import { useEffect, useState } from "react";

interface Event {
    eventId: string;
    eventName: string;
}

function App() {
    const [email, setEmail] = useState("");
    const [loggedInEmail, setLoggedInEmail] = useState<string | null>(null);
    const [loggedInRole, setLoggedInRole] = useState<string | null>(null);
    const [organizationId, setOrganizationId] = useState<string | null>(null);

    const [error, setError] = useState("");
    const [view, setView] = useState("dashboard");

    const [events, setEvents] = useState<Event[]>([]);
    const [eventsError, setEventsError] = useState("");
    const [loadingEvents, setLoadingEvents] = useState(false);

    useEffect(() => {
        const cookies = document.cookie.split("; ");

        const emailCookie = cookies.find(row =>
            row.startsWith("demoUserEmail=")
        );

        const roleCookie = cookies.find(row =>
            row.startsWith("demoUserRole=")
        );

        const organizationCookie = cookies.find(row =>
            row.startsWith("demoOrganizationId=")
        );

        if (emailCookie && roleCookie) {
            setLoggedInEmail(
                decodeURIComponent(emailCookie.split("=")[1])
            );

            setLoggedInRole(
                decodeURIComponent(roleCookie.split("=")[1])
            );
        }

        if (organizationCookie) {
            setOrganizationId(
                decodeURIComponent(organizationCookie.split("=")[1])
            );
        }
    }, []);

    useEffect(() => {
        if (view !== "events" || !organizationId) {
            return;
        }

        const fetchEvents = async () => {
            setLoadingEvents(true);
            setEventsError("");

            try {
                const response = await fetch(
                    `http://localhost:5000/api/events/organization/${organizationId}`
                );

                if (!response.ok) {
                    throw new Error("Unable to retrieve events.");
                }

                const data = await response.json();
                setEvents(data);
            }
            catch {
                setEventsError("Could not load organization events.");
            }
            finally {
                setLoadingEvents(false);
            }
        };

        fetchEvents();
    }, [view, organizationId]);

    const handleLogin = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError("");

        try {
            const response = await fetch(
                "http://localhost:5000/api/authentication/login",
                {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify({
                        email: email.trim()
                    })
                }
            );

            const data = await response.json();

            if (!response.ok) {
                setError(data.message || "Login failed.");
                return;
            }

            document.cookie =
                `demoUserEmail=${encodeURIComponent(data.email)}; max-age=604800; path=/; SameSite=Lax`;

            document.cookie =
                `demoUserRole=${encodeURIComponent(data.role)}; max-age=604800; path=/; SameSite=Lax`;

            document.cookie =
                "demoOrganizationId=; max-age=0; path=/; SameSite=Lax";

            setLoggedInEmail(data.email);
            setLoggedInRole(data.role);
            setOrganizationId(data.organizationId ?? null);
            setView("dashboard");
        }
        catch {
            setError("Unable to connect to the server.");
        }
    };

    const handleLogout = () => {
        document.cookie =
            "demoUserEmail=; max-age=0; path=/; SameSite=Lax";

        document.cookie =
            "demoUserRole=; max-age=0; path=/; SameSite=Lax";

        document.cookie =
            "demoOrganizationId=; max-age=0; path=/; SameSite=Lax";

        setLoggedInEmail(null);
        setLoggedInRole(null);
        setOrganizationId(null);
        setEmail("");
        setView("dashboard");
    };

    if (loggedInEmail) {
        return (
            <main>
                <h1>UNCC Student Achievement System</h1>

                <p>Welcome, {loggedInEmail}</p>

                {loggedInRole === "OrgMember" && (
                    <>
                        {view === "dashboard" && (
                            <>
                                <h2>Organization Dashboard</h2>

                                <button onClick={() => setView("awards")}>
                                    My Awards
                                </button>

                                <button onClick={() => setView("events")}>
                                    Organization Events
                                </button>
                            </>
                        )}

                        {view === "events" && (
                            <>
                                <h2>Organization Events</h2>

                                <button onClick={() => setView("dashboard")}>
                                    Back to Dashboard
                                </button>

                                {loadingEvents && <p>Loading events...</p>}

                                {eventsError && <p>{eventsError}</p>}

                                {!loadingEvents && !eventsError && events.length === 0 && (
                                    <p>No events found for your organization.</p>
                                )}

                                <ul>
                                    {events.map(event => (
                                        <li key={event.eventId}>
                                            {event.eventName}
                                        </li>
                                    ))}
                                </ul>
                            </>
                        )}

                        {view === "awards" && (
                            <>
                                <h2>My Awards</h2>

                                <p>Awards will be displayed here.</p>

                                <button onClick={() => setView("dashboard")}>
                                    Back to Dashboard
                                </button>
                            </>
                        )}
                    </>
                )}

                {loggedInRole === "Student" && (
                    <>
                        <h2>Student Dashboard</h2>
                        <p>Your student dashboard will go here.</p>
                    </>
                )}

                <button onClick={handleLogout}>
                    Logout
                </button>
            </main>
        );
    }

    return (
        <main>
            <h1>UNCC Student Achievement System</h1>

            <h2>Login</h2>

            <form onSubmit={handleLogin}>
                <div>
                    <label htmlFor="email">UNCC Email</label>
                    <br />

                    <input
                        id="email"
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        placeholder="redacted-3b63a36a52@example.com"
                        required
                    />
                </div>

                {error && <p>{error}</p>}

                <button type="submit">
                    Login
                </button>
            </form>
        </main>
    );
}

export default App;

