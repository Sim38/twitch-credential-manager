from helper import run_app
from helper import parse_result


def test_initial_reset():
    result = run_app("config", "reset")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["success"] == True


def test_version():
    result = run_app("--version")

    assert result["exit_code"] == 0
    assert "1.1.0" in result["stdout"]
    assert result["stderr"] == ""


def test_help():
    result = run_app("--help")

    assert result["exit_code"] == 0
    assert "get" in result["stdout"]
    assert "authenticate" in result["stdout"]


def test_invalid_command():
    result = run_app("aassadas")

    assert result["exit_code"] == 1


def test_remove_command():
    result = run_app("remove")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["success"] == True


def test_unauthenticated_get_command():
    result = run_app("get")
    json = parse_result(result)

    assert result["exit_code"] == 4
    assert json["error"]["code"] == "credential_not_found"


def test_unauthenticated_status_command():
    result = run_app("status")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["authenticated"] == False
    assert json["access_token_status"] == None
    assert json["twitch_user"] == None


def test_unauthenticated_refresh_command():
    result = run_app("refresh")
    json = parse_result(result)

    assert result["exit_code"] == 4
    assert json["error"]["code"] == "credential_not_found"


def test_authenticate_command():
    result = run_app("authenticate")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["success"] == True
    assert "successful" in json["message"]


def test_authenticated_get_command():
    result = run_app("get")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["twitch_user"] != None
    assert json["access_token"] != None
    assert json["refresh_token"] != None
    assert json["is_expired"] == False


def test_authenticated_status_command():
    result = run_app("status")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["authenticated"] == True
    assert json["access_token_status"] != None
    assert json["twitch_user"] != None


def test_authenticated_refresh_command():
    result = run_app("refresh")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["success"] == True
