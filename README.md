# Deployagram .NET Emailer Demo

A minimal ASP.NET Core (.NET 10) HTTP service, and a service test suite written with xUnit v3. It is the .NET
port of the Node.js and Java Emailer demos. The application is unchanged; the tests are instrumented with
Deployagram (see below).

The application plays the part of an **Emailer**: it accepts a request to send an email and logs it. It does not
actually send anything.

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
    DeployagramInstrumentation.cs    turns on Deployagram for the test run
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

Both test classes are black-box service tests. The fixture starts `Emailer` in-process on port `8080`, and the
tests call it over HTTP through the Deployagram HTTP Proxy.

* `ReceiveEmailTest` POSTs a valid email and asserts a `204`.
* `RejectInvalidEmailRequestTest` asserts a `400` for a body that is not valid JSON, and a `405` for a request
  that is not a `POST`.

## Deployagram instrumentation

The tests use the `Deployagram.XUnit` package (with its `Deployagram.*` dependencies), which is installed from the
local feed in `nuget.config`. The test traffic goes through the Deployagram HTTP Proxy, and the Collector records it.

```
  ReceiveEmailTest ──► Deployagram HTTP Proxy (Docker) ──► Emailer
  (plays "DontForget")                                    (test process, port 8080)
                                  │
                                  ▼
                              Collector ──► Deployagram Cloud (when flushed)
```

* `DeployagramInstrumentation.cs` registers the Deployagram run fixture and test hook for the whole assembly.
* Each test class names its caller and callee with `[DeployagramConfig]` attributes.
* The Collector is found or started by `Deployagram.Environment`: a running Collector is reused if exactly one
  is running, otherwise a new one is started on a free port. Containers the tests start are stopped at the end.
* `.env` in this folder holds the licence key (and cloud credentials if the tests use them). `dotnet test` loads it.

### Pipeline

`.github/workflows/prod-release.yml` builds and tests the Emailer, starts a Collector first, marks the test run
complete, runs a contract query, flushes the run to Deployagram Cloud, runs a contract check and then pretends to
deploy to Prod. It is started by hand (`workflow_dispatch`).

## License Files

You will need to obtain a license to be able to use Deployagram. This can be done through the deployagram.com site.

Put the two licence files in this folder. Git ignores both:

- `.env` with `DEPLOYAGRAM_LICENSE_KEY=<your key>`, and the cloud credentials if the tests use them
- `.deployagram`, the licence file that comes with your key

Without a licence the Proxy or Collector stops at start-up, and the tests fail.

The pipeline needs these repository secrets: `DEPLOYAGRAM_CLIENT_ID`, `DEPLOYAGRAM_CLOUD_USERNAME`,
`DEPLOYAGRAM_CLOUD_PASSWORD`, `DEPLOYAGRAM_LICENSE_KEY` and `DEPLOYAGRAM_LICENSE`.
