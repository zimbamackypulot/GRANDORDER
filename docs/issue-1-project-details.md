# Grand Order Airline: Project Details

Report for [issue #1, "create details"](https://github.com/zimbamackypulot/GRANDORDER/issues/1).

## Developers

As listed on the About Us screen of the application:

- Antiojo, Axel John I.
- Bañez, Edrian Christopher
- Dizon, Aina B.
- Galang, Prince Jezreel T.
- Ignacio, Cyrel Dwight G.

## Tech stack

| Area | Desktop app | Website |
|---|---|---|
| Language | C# | C#, HTML, CSS, a little JavaScript |
| Framework | .NET 9, Windows Forms | .NET 9, ASP.NET Core Razor Pages |
| Database | MySQL / MariaDB (XAMPP) | TiDB Cloud Starter (MySQL-compatible) |
| Database library | MySql.Data 9.3.0 | MySql.Data 9.3.0 |
| Email | Gmail SMTP (`System.Net.Mail`) | Gmail SMTP (`System.Net.Mail`) |
| Login | PBKDF2 password hashes | PBKDF2 password hashes, cookie authentication |
| AI | none | Anthropic C# SDK 13.25.0 (optional) |
| Hosting | Windows PC | Vercel (Docker container) |

Source control: Git and GitHub.

## 1. Overview

Grand Order Airline is an airline reservation system made as a school project. Visitors search flights,
customers book seats and check in, and administrators manage routes, promos and reservations.

It has two versions:

| | Desktop app | Website |
|---|---|---|
| Folder | `Airline/Airline` | `web` |
| Technology | C# WinForms, .NET 9 | C# ASP.NET Core Razor Pages, .NET 9 |
| Database | MySQL / MariaDB (XAMPP) | MySQL-compatible online database (TiDB Cloud) |
| Runs on | Windows PC (64-bit) | Any browser |
| Deployment | `Airline.exe` copied to a PC | Vercel, using `web/Dockerfile.vercel` |
| Live address | none | https://grandorder.vercel.app |

The two versions use **separate databases**. Accounts and bookings made in one do not appear in the other.

## 2. Users

| User | What they can do |
|---|---|
| Visitor | See the landing page, search flights, sign up, log in, reset a password |
| Customer | Book flights, manage bookings and profile |
| Administrator | Manage airlines, routes, promos and reservations, and see reports |

## 3. Features

### Both versions
- Landing page with flight search, tourist spots and current promos
- Sign-up with a 6-digit code sent to a Gmail address, and password reset by code
- One login for customers and administrators
- Booking in four classes (Economy, Premium, Business, First) with a seat map; booked seats are blocked
- Ticket view and printing, My Bookings with cancellation, My Profile
- Admin management of airlines, sectors (routes and fares), promos and reservations
- Archive of cancelled reservations and CSV export

### Website only
- Top menu: Book, Explore, Manage, Prepare, Grand Miles, Help
- Flight schedule page
- Assistant for questions about flights and fares. It gives built-in answers; AI answers (Claude) need an
  `ANTHROPIC_API_KEY`, which is not set up yet
- E-ticket and booking status emails
- Online check-in and boarding pass
- Sales reports (by route, class and month) and a customer list for administrators
- Grand Miles: a demo point total, 1 mile per PHP 100 of confirmed bookings

### Desktop only
- About Us screen
- Reservation list that refreshes automatically

## 4. How booking works

1. The customer chooses the route, class, trip type, date and number of passengers.
2. The customer picks one seat per passenger on the seat map and may apply a promo.
3. The system computes the fare from the route and saves the booking as **Pending** with a PNR (for example P0001).
4. An administrator changes the status to **Confirmed** or **Cancelled**.
5. On the website, a confirmed customer can check in from 2 days before the flight and print a boarding pass.

## 5. Database

| Table | Holds |
|---|---|
| `users` | Accounts, contact details, hashed passwords, role |
| `aircraft` | Aircraft type, airline name, seat counts |
| `sector` | Routes, flight days, fare per class |
| `promos` | Promo name and discount percent |
| `reservation` | Bookings: passenger, route, date, class, seats, fare, status |
| `email_codes` | Website: pending verification codes |
| `web_keys` | Website: keys that protect login cookies |
| `login_fails` | Website: recent wrong passwords, for lockout |

Both versions create the tables on first run. The sample data has 12 routes between Manila, Cebu, Davao and
Boracay. **Routes, fares, flight days and promos are made-up sample data.**

## 6. Security (website)

- Passwords stored as salted PBKDF2 hashes
- Parameterised database queries
- Anti-forgery tokens on forms, and ownership checks on tickets and boarding passes
- Admin pages restricted to the administrator role
- Login lockout after repeated wrong passwords, and request rate limits
- Login sessions expire, and end when the password changes
- Security headers, including a Content Security Policy
- Secrets are read from environment variables, not stored in the code

This has not had an independent security audit.

## 7. Setup

### Desktop
1. Install XAMPP and start **MySQL**.
2. Run `Airline.exe`. To send email codes, fill in the `email.txt` file it creates.

See the [README](../README.md) for details.

### Website
1. Create a MySQL-compatible online database.
2. Import the repository into Vercel with **Root Directory** `web` and **Framework Preset** `Container`.
3. Set these environment variables, then deploy:

| Variable | Purpose |
|---|---|
| `DB_CONNECTION` | Database connection string |
| `GMAIL_USER` | Gmail address that sends emails |
| `GMAIL_APP_PASSWORD` | Gmail App Password for that address |
| `ANTHROPIC_API_KEY` | Optional, for AI answers in the assistant |

## 8. Testing results

Tests were run on 28 December 2026 by script, on a local test database with a stand-in mail server.
Each number is the result of the last run of that group.

### Desktop app

| Test group | Covers | Result |
|---|---|---|
| Screen flow | Sign-up, admin and customer login, admin saving, booking with a seat, ticket status | 19 / 19 passed |
| Accounts | Login by role, email code, wrong code, password reset, Gmail-only rule, show password | 18 / 18 passed |
| Landing page and new features | Flight search, navigation, booking, cancelling, profile, CSV export, auto-refresh, totals | 18 / 18 passed |

### Website

| Test group | Covers | Result |
|---|---|---|
| Core flow | Landing page, registration, login, seat map, booking, double booking, ownership, password reset | 25 / 25 passed |
| Admin | Access control, dashboard, reservations, CSV export, sectors, promos, airlines | 16 / 16 passed |
| Assistant, schedule, profile | Built-in answers, AI request (stand-in AI server), profile changes | 12 / 12 passed |
| E-ticket, check-in, reports | Emails, check-in rules, boarding pass, sales report, customer list | 12 / 12 passed |
| Security | Headers, caching, password rule, session ending, lockout, rate limit | 9 / 9 passed |

The core flow, admin and assistant groups were run before the security changes and were not run again after them.
The e-ticket, check-in and reports group was run again after them and passed.

### Checks on the live website
- Pages load, and private pages ask for a login
- Flight search and the assistant's built-in answer return the right route and fare
- Security headers are sent, and a wrong password is refused

### Not yet tested
- Booking and receiving a real email on the live website
- AI answers with a real API key
- Printing on a real printer
- The desktop app on a second computer
- The desktop city lists, changed after the desktop tests

## 9. Known limitations

- No online payment
- A round trip costs the same as one way, and every passenger pays the full fare
- Booking does not check that the travel date is one of the route's flight days
- The README still describes only the desktop app
- The logo resembles the Fate/Grand Order emblem, which belongs to its owners; replace it before any use beyond school
