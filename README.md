# HairSaloon Backend

An ASP.NET Core 8 Web API for booking hair salon appointments. A signed-in customer books a service with a stylist for a date and time, gets a confirmation email, and can cancel the appointment before it happens. Customers can also send a support request. A public-facing list shows which stylist slots are taken, without revealing who booked them.

This is a personal project. It is a learning and portfolio codebase, not a hosted service.

## Contents

- [Features](#features)
- [Tech stack](#tech-stack)
- [Solution layout](#solution-layout)
- [Business rules](#business-rules)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [Email confirmations](#email-confirmations)
- [Authentication](#authentication)
- [API reference](#api-reference)
- [Running the tests](#running-the-tests)
- [Security notes](#security-notes)
- [Known limitations](#known-limitations)

## Features

- **Accounts:** sign up, log in, log out, and fetch the current user.
- **Appointments:** book an appointment with a stylist, cancel your own future appointment, and list your appointments.
- **Availability list:** a list of upcoming, confirmed slots showing stylist, service and time only. No customer names, phone numbers or emails are returned.
- **Customer support:** submit a support request, list requests, and close a request.
- **Confirmation email:** sent after each booking. A failed email is logged and does not undo the booking.
- **Security basics:** passwords are hashed with PBKDF2, the owner of an appointment comes from the token and not from the request, and internal error messages are not returned to clients.

## Tech stack

| Area | Technology |
| --- | --- |
| Framework | ASP.NET Core Web API on .NET 8 |
| Data access | Entity Framework Core 7 with SQL Server |
| Application layer | MediatR (command and query handlers), AutoMapper, FluentValidation |
| Authentication | JWT bearer tokens, delivered in an HttpOnly cookie |
| Password hashing | `Microsoft.AspNetCore.Identity` `PasswordHasher` (PBKDF2) |
| Email | [MailKit](https://github.com/jstedfast/MailKit) over SMTP |
| API docs | Swagger UI (Swashbuckle) |
| Tests | xUnit with the EF Core in-memory provider |

## Solution layout

The solution is `HairSaloon.Backend.sln`. It has six projects.

```
HairSaloon.Backend.sln
├── HairSaloon.Domain/        Entities (Appointment, CustomerSupport, User) and status enums
├── HairSaloon.Application/   Use cases: one folder per command or query, DTOs, validators,
│                             exceptions, pipeline behaviours, password helper, service interfaces
├── HairSaloon.Persistence/   DbContext, EF configurations, migrations, repositories, unit of work,
│                             interceptors (audit fields, soft delete, domain events)
├── HairSaloon.Http/          SMTP email sender and its settings, registered with AddHttp()
├── HairSaloon.API/           Web host: controllers, JWT and cookie auth, exception middleware, Swagger
└── HairSaloon.Tests/         xUnit tests for booking, cancellation, privacy and password rules
```

Requests flow from a controller to MediatR, then to a handler in `Application`, which uses `IUnitOfWork` and the repositories in `Persistence`. Validation runs in a pipeline behaviour before the handler. Exceptions are mapped to HTTP status codes in `ExceptionHandlingMiddleware`.

## Business rules

**Booking an appointment**

- The appointment owner is always the signed-in user. A client cannot book for someone else.
- The date must be in the future, in UTC.
- The stylist must not already have a confirmed appointment at exactly the same date and time. Returns 409.
- Phone number and email must be valid, and the email is limited to 50 characters.
- Service, stylist, language, customer name and appointment-for are required.
- Each new appointment is saved as confirmed, then a confirmation email is sent.

**Cancelling an appointment**

- Only the owner can cancel. For anyone else the API returns 404, so appointment ids cannot be probed.
- An appointment that is already cancelled returns 409.
- An appointment whose date has passed cannot be cancelled. Returns 400.

**Public availability list**

- Returns only confirmed appointments whose date is still ahead, ordered by date.
- Each item contains `id`, `stylist`, `service` and `date` only.

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Developer, Express or LocalDB). The default connection string points at the default local instance (`Data Source=.`) with Windows authentication.
- An SMTP account if you want confirmation emails to send. See [Email confirmations](#email-confirmations).

### 1. Clone the repository

```powershell
git clone https://github.com/AdamBinAamir/HairSaloon.Backend.git
cd HairSaloon.Backend
```

### 2. Set the JWT signing key

The repository does not contain a working signing key. The config files hold the placeholder `***REMOVED***`, so the app will fail to issue or validate tokens until you set one. The key must be at least 32 characters (256 bits) for HMAC SHA-256.

Generate a random key in PowerShell:

```powershell
$bytes = New-Object byte[] 48
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

Then set it with either option.

Environment variable, for the current PowerShell session:

```powershell
$env:JwtConfiguration__SecretKey = "<your key>"
```

User secrets, stored outside the repository:

```powershell
dotnet user-secrets init --project HairSaloon.API
dotnet user-secrets set "JwtConfiguration:SecretKey" "<your key>" --project HairSaloon.API
```

### 3. Check the connection string (optional)

The default connection string is `Data Source=.;Database=HairSaloonDB;Trusted_Connection=True;TrustServerCertificate=True;`. To use a different server, set:

```powershell
$env:ConnectionStrings__HairSaloonSqlConnection = "Server=localhost\SQLEXPRESS;Database=HairSaloonDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 4. Run the API

```powershell
dotnet run --project HairSaloon.API
```

On startup the app applies any pending EF Core migrations to `HairSaloonDB`, creating the database if it does not exist.

Open Swagger at <http://localhost:5267/swagger>. The port comes from `Properties/launchSettings.json`.

> **Port clash:** the CarpoolClub backend also uses port 5267 by default. Change the port in one of the two `launchSettings.json` files if you run both at once.

> **Environment name:** the launch profile sets `ASPNETCORE_ENVIRONMENT=Development.Local`. ASP.NET Core loads `appsettings.Development.json` only for the environment named `Development`, so put local overrides in environment variables or user secrets, not in that file.

## Configuration

| Key | Purpose | Repository value |
| --- | --- | --- |
| `ConnectionStrings:HairSaloonSqlConnection` | SQL Server connection | Local default instance, `HairSaloonDB` |
| `JwtConfiguration:SecretKey` | HMAC key that signs tokens | Placeholder. **Must be set.** |
| `JwtConfiguration:ValidIssuer` | Token issuer | `HairSaloonApi` |
| `JwtConfiguration:ValidAudience` | Token audience | `HairSaloonWeb` |
| `CorsOrigins` | Comma-separated list of allowed browser origins, with credentials | `http://localhost:3000` |
| `ClientUrlSettings:Login` | Front-end login URL setting | `http://localhost:3000/login` |
| `EmailSettings:From` | Sender address, also used as the SMTP login name | Not set. **Needed for email.** |
| `EmailSettings:Password` | SMTP password or app password | Not set. **Needed for email.** |
| `EmailSettings:Host` | SMTP server host | Not set. **Needed for email.** |
| `EmailSettings:Port` | SMTP server port | Not set. **Needed for email.** |
| `EmailSettings:EnableSsl` | Present in the settings class, not read by the sender | Not set |
| `AllowedHosts` | Standard ASP.NET Core host filter | `*` |

Any key can be overridden with an environment variable using `__` in place of `:`. Keep `EmailSettings:Password` in user secrets or an environment variable, never in a committed file.

## Email confirmations

After a booking is saved, `CreateAppointmentCommandHandler` sends a plain-text email to the customer's address with the service, stylist and date. The date is written with the label "UTC", so the client should send times in UTC.

The sender logs in to the SMTP server with `EmailSettings:From` and `EmailSettings:Password`. Use an app password if your provider requires one. Set these keys before you expect emails to arrive:

```powershell
$env:EmailSettings__From = "<sender address>"
$env:EmailSettings__Password = "<smtp password>"
$env:EmailSettings__Host = "<smtp host>"
$env:EmailSettings__Port = "587"
```

If the email settings are missing or the send fails, the failure is logged as a warning and the booking still succeeds.

## Authentication

1. `POST /api/Account/signup` creates the user. The password is hashed before it is stored.
2. `POST /api/Account/login` checks the email and password. On success it:
   - sets an `Access-Token` cookie that is `HttpOnly`, `Secure` and `SameSite=None`, with a 5-hour cookie lifetime;
   - returns the current user's details.
3. Protected endpoints read the token from that cookie. The JWT inside it expires after 60 minutes, so a user must log in again after that.
4. `POST /api/Account/logout` deletes the cookie. It does not revoke the JWT, which stays valid until it expires.

The token carries the user id (`NameIdentifier`), name, email and mobile phone.

Because the cookie is `Secure` and `SameSite=None`, browsers send it only over HTTPS. Most browsers make an exception for `localhost`. A front end on another origin must be listed in `CorsOrigins`, and its requests must include credentials.

## API reference

All routes are under `/api`. "Auth" means the request must carry a valid `Access-Token` cookie.

### Account

| Method | Route | Auth | Body | Returns |
| --- | --- | --- | --- | --- |
| POST | `/api/Account/signup` | No | `{ "userName", "emailAddress", "phoneNumber", "password", "name" }` | Created user |
| POST | `/api/Account/login` | No | `{ "emailAddress", "password" }` | Current user, and sets the cookie. 401 if the login is wrong. |
| POST | `/api/Account/logout` | Yes | none | Clears the cookie |
| GET | `/api/Account/get-current-user` | Yes | none | Current user |

### Appointments

| Method | Route | Auth | Body or query | Returns |
| --- | --- | --- | --- | --- |
| POST | `/api/Appointment/create` | Yes | `{ "service", "stylist", "appointmentFor", "language", "extraInfo", "customerName", "customerPhone", "customerEmail", "date" }`. `extraInfo` is optional. | Created appointment |
| POST | `/api/Appointment/cancel` | Yes | `{ "id" }` | Cancelled appointment |
| GET | `/api/Appointment/get-user-appointments` | Yes | none | Your own appointments |
| GET | `/api/Appointment/get-all` | Yes | none | Upcoming confirmed slots (`id`, `stylist`, `service`, `date`) |

`get-all` requires sign-in, because the controller is protected. It does not return customer details.

### Customer support

| Method | Route | Auth | Body | Returns |
| --- | --- | --- | --- | --- |
| POST | `/api/CustomerSupport/create` | Yes | `{ "message", "fullName", "phone", "email", "purpose" }` | Created request, status Open |
| POST | `/api/CustomerSupport/close` | Yes | `{ "id" }` | Closed request |
| GET | `/api/CustomerSupport/get-all` | Yes | none | All requests |

See [Known limitations](#known-limitations) for the ownership gap on the support endpoints.

### Errors

| Status | When |
| --- | --- |
| 400 | Validation failed, or the appointment date has already passed |
| 401 | Not signed in, or wrong email or password |
| 404 | The appointment was not found, or it belongs to someone else |
| 409 | Conflict: stylist already booked at that time, or appointment already cancelled |
| 500 | Unexpected error. The response body is a generic message. The details are written to the server log. |

## Running the tests

```powershell
dotnet test HairSaloon.Backend.sln
```

The suite has 10 tests in two files:

- `AppointmentTests.cs` (8 tests) covers the owner coming from the token, the double-booking rule, booking still saving when the email fails, cancelling your own appointment, refusing to cancel someone else's, hiding cancelled appointments and customer details from the public list, and listing only your own appointments.
- `PasswordTests.cs` (2 tests) covers a wrong password being rejected, and a legacy plain-text password being upgraded to a hash on login.

The tests use an EF Core in-memory database and a fake email sender through `Harness.cs`, so they need no SQL Server and send no email.

## Security notes

- Passwords are hashed with PBKDF2 through ASP.NET Core's `PasswordHasher`. A password stored as plain text is checked once, then replaced with a hash on the next successful login.
- The appointment owner comes from the token. Creating, cancelling and listing your own appointments cannot be done for another user.
- The public slot list has no customer names, phone numbers, emails or user ids.
- Internal exceptions are logged in full, but the client receives only a generic message.
- Keys and SMTP passwords are not stored in the repository. Earlier commits did contain a signing key. The history was rewritten to remove it. If you ever ran an older build with that key, rotate it.

## Known limitations

These are known gaps in a personal project, listed so nobody mistakes them for finished behaviour.

- **Support requests are not owner-checked.** Any signed-in user can list all support requests and close any of them. The fix is to store the creator on each request and filter by it, unless the support desk is meant to see everything, in which case the endpoints should require an admin role.
- **Race on double booking.** The stylist check and the save are not atomic. Two requests for the same slot at the same moment can both succeed. The fix is a unique index on confirmed `(Stylist, Date)` pairs, or a transaction with a lock.
- **Exact-time matching.** Two appointments conflict only when their times are exactly equal. Overlapping times, such as 10:00 and 10:30 for a 60-minute service, are not detected. Services have no duration in the model.
- **Free-text fields.** Stylist, service, language and "appointment for" are free text, not lookups, so spelling variants are not matched.
- **Logout does not revoke tokens.** A copied JWT works until it expires, 60 minutes after login.
- **Email address is not verified.** Nothing confirms the customer owns the address they booked with, so a confirmation can go to anyone who types it in.
- **`EnableSsl` is unused.** The sender connects with `SecureSocketOptions.Auto`, so the setting has no effect.
- **No rate limiting** on sign-up, login or support requests.
- **Application Insights** is wired in through `AddApplicationInsightsTelemetry()`. Remove that call if you do not use it.
