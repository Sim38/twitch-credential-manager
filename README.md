# Twitch Crecdential Manager

A Window CLI tool built using .NET for managing Twitch OAuth credentials.

Twitch Credential Manager provides a centralized way for applications to obtain and manage Twitch API credentials. Instead of implementing OAuth authentication and storage separately, applications can invoke this CLI to retrieve credentials when needed.

# Features

- CLI interface - Retrieve credentials and manage authentication through simple commands
- JSON output - Designed for integration with other applications
- OAuth Authentication - Authenticate with Twitch through your browser
- Windows credential storage - Store Twitch access and refresh token using Windows Credential Manager
- Automatic token refresh - Refresh expired access tokens when possible
- Configurable settings - Customize the OAuth callback port and timeout, with an optional Client ID override

# Requirements

- Windows

# Usage

## Authentication

`TwitchCredentialManager authenticate`

This starts the Twitch OAuth authorization flow in your browser. The callback server is hosted on `localhost` port `20313` on default. After successful authentication, the credentials are stored in Windows Credential Manager

### Successful response:

```json
{ "success": true, "message": "Authentication successful." }
```

Exit code: 0

### Unsuccessful authentication:

```json
{
  "success": false,
  "error": {
    "code": "authentication_error",
    "message": "Missing authorization code."
  }
}
```

Exit code: 3

## Retrieve credentials

`TwitchCredentialManager get`

Retrieves the stored Twitch credentials from Windows Credential Manager. If the access token has expired, the application attempts to refresh it using the refresh token before returning the credentials.

User must be authenticated using `TwitchCrecentialManager authenticate` first.

### Successful response:

```json
{
  "twitch_user": {
    "id": "123456789",
    "login": "johndoe",
    "display_name": "JohnDoe"
  },
  "access_token": "cv97y8967fake67y0dc9h039j",
  "refresh_token": "fn98234hqwef02869fake6938vceym",
  "scope": ["channel:manage:polls", "channel:read:polls"],
  "token_type": "bearer",
  "expires_at": "2026-12-25T20:32:45.6385454+00:00",
  "is_expired": false
}
```

Exit code: 0

### Not authenticated response:

```json
{
  "success": false,
  "error": {
    "code": "credential_not_found",
    "message": "Credential not found."
  }
}
```

Exit code: 4

## Check authentication status

`TwitchCredentialManager status`

Checks the current authentication status without starting an authentication flow.

### Successful response:

```json
{
  "authenticated": true,
  "access_token_status": {
    "valid": true,
    "expires_at": "2026-12-25T20:32:45.6385454+00:00"
  },
  "twitch_user": {
    "id": "123456789",
    "login": "johndoe",
    "display_name": "JohnDoe"
  }
}
```

Exit code: 0

### Not authenticated response:

```json
{ "authenticated": false, "access_token_status": null, "twitch_user": null }
```

Exit code: 0

## Refresh credentials

`TwitchCredentialManager refresh`

Refreshes the stored access token using the stored refresh token.

### Successful response:

```json
{ "success": true, "message": "Refreshed access token successfully." }
```

Exit code: 0

### Not authenticated response:

```json
{
  "success": false,
  "error": {
    "code": "credential_not_found",
    "message": "Credential not found."
  }
}
```

Exit code: 4

## Remove credentials

`TwitchCredentialManager remove`

Removes the credentials stored locally on Windows Credential Manager

### Successful response:

```json
{ "success": true, "message": "Removed locally stored twitch credential." }
```

Exit code: 0

## Configuration

Twitch Credential Manager supports configurable application settings.

The configuration file is stored under:
`%AppData%\TwitchCredentialManager\config.json`

### View all settings

`TwitchCredentialManager config get`

Example output:

```json
{
  "client_id": "tw1tchcl13nt1d",
  "http_port": 20313,
  "http_timeout": 60
}
```

Exit code: 0

### Retrieve individual setting

`TwitchCredentialManager config get client-id`

Example output:

```json
{ "client_id": "tw17chcl13n71d" }
```

Exit code: 0

### Reset settings back to default

`TwitchCredentialManager config reset`

Example output:

```json
{ "success": true, "message": "Credential reset successfully." }
```

Exit code: 0

### Update a setting

`TwitchCredentialManager config set client-id n3wtw17chcl13n7`

Example output:

```json
{ "success": true, "message": "Credential updated successfully." }
```

Exit code: 0

### Updating scopes

Scopes should be provided as space-separated values:

`TwitchCredentialManager config set scopes "channel:manage:broadcast channel:manage:clips channel:manage:moderators channel:manage:videos"`

The quotation marks ensure the entire scope list is passed as a single argument.

### Available settings:

| Setting      | Description                                       | Default                                                  | Value format           |
| ------------ | ------------------------------------------------- | -------------------------------------------------------- | ---------------------- |
| client-id    | Twitch application Client ID override             | Built-in default                                         | String                 |
| http-port    | Local OAuth callback server port                  | 20313                                                    | Integer                |
| http-timeout | OAuth callback timeout in seconds                 | 60                                                       | Integer                |
| scopes       | OAuth permissions requested during authentication | ["user:bot","channel:manage:polls","channel:read:polls"] | Space-separated string |

> **_NOTE:_** The built-in Client ID is used when no override is configured. Please set the `client-id` if you wish to use your own [Twitch Application](https://dev.twitch.tv/docs/authentication/register-app/) for the OAuth flow.

## Exit Codes

The application uses standard output streams and process exit codes to communicate command results.

- Success (exit code 0): The command's result is written to `stdout` in JSON format.
  - Data-retrieval commands return the requested data directly.
  - Operations return a JSON response containing a success message.
- Failure (non-zero exit code): Error details are written to `stderr` in JSON format.

Applications consuming Twitch Credential Manager should check the process exit code before parsing the output.

| Exit Code | Error Code           | Description           |
| --------- | -------------------- | --------------------- |
| 0         | -                    | Success               |
| 1         | invalid_arguments    | Invalid arguments     |
| 2         | general_error        | General error         |
| 3         | authentication_error | Authentication failed |
| 4         | credential_not_found | Credential not found  |
| 5         | port_already_in_use  | Port already in use   |

> **_NOTE:_** If encounter a `port_already_in_use` error, try configuring a different HTTP callback port.
>
> The default Twitch Application supports the following ports: `6767`, `6768`, `6769`, `6967`, `6968`, `6969` and `20313`.
>
> If all supported ports are unavailable, you can [register your own Twitch Application](https://dev.twitch.tv/docs/authentication/register-app/) and configure a custom redirect URL and port. Make sure to use `config set client-id` to your own Twitch Application's Client ID.

# Integration

Twitch Credential Manager is designed to be used by other applications.

Instead of implementing Twitch OAuth authentication and credential storage independently, applications can invoke Twitch Credential Manager as a subprocess to retrieve and manage Twitch credentials.

## 1. Retrieving Credentials

Applications can execute Twitch Credential Manager through a subprocess and read its JSON output.

For example, using Python:

```python
import subprocess
import json


def run_app(*args):
    result = subprocess.run(
        ["TwitchCredentialManager", *args], capture_output=True, text=True
    )

    # Successful responses are returned through stdout.
    if result.returncode == 0:
        return json.loads(result.stdout)

    # Error responses are returned through stderr.
    return json.loads(result.stderr)


if __name__ == "__main__":
    credentials = run_app("get")
    print(f"Authenticated as {credentials['twitch_user']['login']}")
```

Other applications can use the same approach with their preferred programming language.

> **IMPORTANT:** Treat returned credentials as secrets. Avoid logging or exposing access tokens and refresh tokens.

### CLI Output

Twitch Credential Manager communicates command results through standard output streams and process exit codes.

| Result             | Output                                |
| ------------------ | ------------------------------------- |
| Successful command | JSON on `stdout`                      |
| Failed command     | JSON on `stderr`                      |
| Exit code          | `0` for success; non-zero for failure |

Applications should check the exit code before processing the response.

See the [Exit Codes](#exit-codes) section for more information.

## 2. Using Credentials with the Twitch API

When making Twitch API requests using credentials obtained from Twitch Credential Manager, applications must also provide the Twitch application Client ID.

[Twitch API requests](https://dev.twitch.tv/docs/api/get-started) requires the following headers:

```
Authorization: Bearer <ACCESS_TOKEN>
Client-Id: <CLIENT_ID>
```

- The `ACCESS_TOKEN` can be retrieved via `TwitchCredentialManager get`.
- The `CLIENT_ID` identifies the Twitch Application associated with the access token, and can be retrieved via `TwitchCredentialManager config get client-id`.

### Creating a Twitch Poll example

The following example demonstrate how to retrieve credentials and use them to create a **Twitch Poll** through the [Twitch API](https://dev.twitch.tv/docs/api/polls).

First install the required python package:

```bash
pip install requests
```

Then:

```python
import requests

def create_poll(client_id, broadcaster_id, access_token):
    url = "https://api.twitch.tv/helix/polls"

    headers = {
        "Authorization": f"Bearer {access_token}",
        "Client-Id": client_id,
        "Content-Type": "application/json",
    }

    payload = {
        "broadcaster_id": broadcaster_id,
        "title": "Streaming next Tuesday. Which time works best for you?",
        "choices": [
            {"title": "9AM"},
            {"title": "10AM"},
            {"title": "7PM"},
            {"title": "8PM"},
            {"title": "9PM"},
        ],
        "duration": 300,
    }

    response = requests.post(url, headers=headers, json=payload)

    print("Status Code:", response.status_code)
    print("Response:", response.json())


if __name__ == "__main__":
    client_id = run_app("config", "get", "client-id")["client_id"]

    credentials = run_app("get")
    access_token = credentials["access_token"]
    broadcaster_id = credentials["twitch_user"]["id"]

    create_poll(client_id, broadcaster_id, access_token)
```

For more information, see the [Twitch Create Poll API reference](https://dev.twitch.tv/docs/api/polls).
