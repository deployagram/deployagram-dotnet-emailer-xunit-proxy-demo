# .NET Emailer Demo

A minimal ASP.NET Core (.NET 10) service that accepts an email request over HTTP, and a service test suite written with
xUnit v3.

## What it does

The application listens on port `8080` for one request:

```
POST /Emailer/email
Accept: application/json
Content-Type: application/json

{
  "email": "random@anemail.com",
  "subject": "Any subject is valid",
  "body": "Plain text body for an email"
}
```

| Situation                | Response                                           |
|--------------------------|----------------------------------------------------|
| Valid request            | `204 No Content`                                   |
| Body is not valid JSON   | `400 Bad Request`                                  |
| Any method except `POST` | `405 Method Not Allowed`                           |

On a valid request it writes a line to the console.

## Tech

* .NET 10 SDK (pinned in `global.json`), ASP.NET Core minimal APIs
* xUnit v3 for the service tests, run with Microsoft.Testing.Platform

## Project layout

```
src/Emailer/                         the application (EmailHandler, EmailParser, Program)
tests/Emailer.Tests/
    EmailerApplicationFixture.cs     starts the Emailer on port 8080 for the tests
    EmailerCollection.cs             runs the test classes one after another (they share the port)
    ReceiveEmailTest.cs              service test for a valid request
    RejectInvalidEmailRequestTest.cs service test for the 400 and 405 responses
```

## Run the application

```bash
dotnet run --project src/Emailer
```

Then, from another terminal:

```bash
curl -i -X POST http://localhost:8080/Emailer/email \
  -H 'Accept: application/json' -H 'Content-Type: application/json' \
  -d '{"email":"test@deployagram.com","subject":"Hello","body":"World"}'
```

## Run the tests

```bash
dotnet build
dotnet test
```

Both test classes are black-box service tests. The fixture starts `Emailer` on port `8080`, and the tests call it over HTTP.

* `ReceiveEmailTest` POSTs a valid email and asserts a `204`.
* `RejectInvalidEmailRequestTest` asserts a `400` for a body that is not valid JSON, and a `405` for a request
  that is not a `POST`.
