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

This starts the Twitch OAuth authorization flow in your browser. The callback server is hosted on `localhost` port `6967` on default. After successful authentication, the credentials are stored in Windows Credential Manager

### Successful response:

```json
{ "success": true, "message": "Authentication successful." }
```

Exit code: 0

## Retrieve credentials

`TwitchCredentialManager get`

Retrieves the stored Twitch credentials from Windows Credential Manager. If the access token has expired, the application attempts to refresh it using the refresh token before returning the credentials.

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
  "http_port": 6967,
  "http_timeout": 60
}
```

Exit code: 0

### Retrieve individual setting

`TwitchCredentialManager config get http_port`

Example output:

```json
{ "http_port": 6967 }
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

`TwitchCredentialManager config set http_timeout 300`

Example output:

```json
{ "success": true, "message": "Credential updated successfully." }
```

Exit code: 0

### Available settings:

| Setting      | Description                           | Default          |
| ------------ | ------------------------------------- | ---------------- |
| client_id    | Twitch application Client ID override | Built-in default |
| http_port    | Local OAuth callback server port      | 6967             |
| http_timeout | OAuth callback timeout in seconds     | 60               |

> **_NOTE:_** The built-in Client ID is used when no override is configured. Please set the `client_id` if you wish to use your own [Twitch Application](https://dev.twitch.tv/docs/authentication/register-app/) for the OAuth flow.

## Exit Codes

The application uses standard output streams and process exit codes to communicate command results.

- Success (exit code 0): The command's result is written to `stdout` in JSON format.
  - Data-retrieval commands return the requested data directly.
  - Operations returns a JSON response containing a success message.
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

> **_NOTE:_** If you're getting `PortAlreadyInUse` error, try and set a different port. The redirect ports that my Twitch Application supports are: `6967`, `6968` and `6969`. If for some reason, all those ports are used, I recommend you to create your own [Twitch Application](https://dev.twitch.tv/docs/authentication/register-app/) with your own custom port

## Integration

Twitch Credential Manager is designed to be used by other applications.

Instead of implementing Twitch OAuth authentication and credential storage independently, an application can invoke the CLI as a subprocess.

### For example, using python:

```python
import subprocess
import json

result = subprocess.run(
    ["TwitchCredentialManager", "get"],
    capture_output=True,
    text=True
)

if result.returncode == 0:
    credentials = json.loads(result.stdout)

    access_token = credentials["access_token"]
    refresh_token = credentials["refresh_token"]
else:
    print("Unable to retrieve Twitch credentials.")
```

Other applications can use the same approach with their preferred programming language.

> **IMPORTANT:** Treat returned credentials as secrets. Avoid logging or exposing access tokens and refresh tokens.
