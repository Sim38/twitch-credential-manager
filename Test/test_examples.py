import subprocess
import json
import requests


def run_app(*args):
    result = subprocess.run(
        ["../bin/Debug/net11.0-windows/TwitchCredentialManager.exe", *args],
        capture_output=True,
        text=True,
    )

    # Successful responses are returned through stdout.
    if result.returncode == 0:
        return json.loads(result.stdout)

    # Error responses are returned through stderr.
    return json.loads(result.stderr)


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

    return response


def test_example_1():
    credentials = run_app("get")

    assert credentials["twitch_user"] != None
    assert credentials["access_token"] != None
    assert credentials["refresh_token"] != None
    assert credentials["is_expired"] == False


def test_example_2():
    client_id = run_app("config", "get", "client-id")["client_id"]

    credentials = run_app("get")
    access_token = credentials["access_token"]
    broadcaster_id = credentials["twitch_user"]["id"]

    response = create_poll(client_id, broadcaster_id, access_token)
    assert response.status_code == 200 or (
        response.status_code == 400
        and "Error.PollAlreadyActive" in response.json()["message"]
    )
