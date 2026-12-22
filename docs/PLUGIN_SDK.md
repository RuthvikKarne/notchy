# Custom activity integrations

Notchy's local activity API is the supported integration surface for scripts, build tools, and desktop apps. It runs on `127.0.0.1` only, is off by default, and requires the per-install bearer token from **Settings › Developer**. The full endpoint reference and examples are in [DEVELOPER_API.md](DEVELOPER_API.md).

## Publish or update an activity

Send `POST /v1/activity` with a stable ID. Sending that ID again updates the same pill activity.

```json
{
  "id": "release-build",
  "title": "Release build",
  "detail": "Compiling x64",
  "progress": 0.45,
  "priority": 40,
  "ttlSeconds": 30
}
```

`progress` is optional and ranges from `0` to `1`. `ttlSeconds` is refreshed whenever the producer posts an update, so crashed producers do not leave stale activities indefinitely. Remove a finished activity with `DELETE /v1/activity/{id}`.

## Send a short notification

Use `POST /v1/notify` for a one-off result such as a completed build or failed deployment. Keep the token private; anyone who can read it can send activities to the local Notchy session.

## C# example

```csharp
using System.Net.Http.Headers;
using System.Net.Http.Json;

using var client = new HttpClient();
client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", Environment.GetEnvironmentVariable("NOTCHIFY_TOKEN"));
await client.PostAsJsonAsync("http://127.0.0.1:9999/v1/activity", new
{
    id = "release-build", title = "Release build", detail = "Compiling x64",
    progress = 0.45, ttlSeconds = 30
});
```

The API currently supports activities and notifications. Rich custom cards and third-party in-process plugins are not part of this interface yet.
