# Grand Order Airline

Windows desktop app (C# WinForms, .NET 9) for airline reservations, with a MySQL / MariaDB database.

It is a desktop program, so it cannot run on a website host (GitHub Pages, Vercel, Netlify and similar).
To deploy it, copy the program to a Windows PC.

## Run it on a PC
1. Install XAMPP and start **MySQL** in the XAMPP Control Panel.
2. Copy `GrandOrderAirline.zip` to the PC, extract it, and double-click `Airline.exe` (64-bit Windows).
   The .NET runtime is included. The database, tables and sample data are created on first run.

## Features
- Landing page with public flight search, destinations and current promos
- Customer: booking with seat map, My Bookings (view ticket, cancel), My Profile (details, password)
- Admin: dashboard totals, airlines, sectors, promos, reservations (auto-refresh), archive, CSV export
- Email verification at sign-up and password reset by emailed code

## Accounts
There is one login screen; the account decides whether you see the admin or customer side.

| Account | Email box | Password |
|---|---|---|
| Admin | `admin` | `pass` |
| Demo customer | `user` | `123` |

New customers use **Create New Account** with a Gmail address and confirm a code sent to it.
**Forgot password** also works by emailed code. Change the demo passwords before real use.
The admin and demo accounts have no real email address, so to reset them by email, change their
`Email` value in the `users` table to a real address.

## Email codes (required for sign-up and forgot password)
On first run the app creates `email.txt` next to `Airline.exe`. Fill it in with the Gmail
account that sends the codes, using an [App Password](https://myaccount.google.com/apppasswords)
(needs 2-Step Verification):

    user=youraddress@gmail.com
    password=abcd efgh ijkl mnop

Do not share or commit this file.

## Database on another computer
Create a file `db.txt` next to `Airline.exe` containing one line:

    server=192.168.1.10;port=3306;user id=airline;password=YOURPASSWORD;database=airline;

The server must allow that user to connect from the network.

## Build
    dotnet publish Airline/Airline/Airline.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist/GrandOrderAirline

## Before real use
This is a school-style project. Passwords are stored as salted hashes, but the database connection and
email password are kept in plain text files beside the program.
