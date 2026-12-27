from helper import run_app
from helper import parse_result


def test_get_default_all():
    result = run_app("config", "get")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["client_id"] == "lcdifqy2pf6zklxwl0hlxdk1cb90oa"
    assert json["http_port"] == 20313
    assert json["http_timeout"] == 60
    assert json["scopes"] == ["user:bot", "channel:manage:polls", "channel:read:polls"]


def test_get_default_client_id():
    result = run_app("config", "get", "client-id")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["client_id"] == "lcdifqy2pf6zklxwl0hlxdk1cb90oa"


def test_get_default_http_port():
    result = run_app("config", "get", "http-port")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["http_port"] == 20313


def test_get_default_http_timeout():
    result = run_app("config", "get", "http-timeout")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["http_timeout"] == 60


def test_get_default_scopes():
    result = run_app("config", "get", "scopes")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["scopes"] == ["user:bot", "channel:manage:polls", "channel:read:polls"]


def test_get_unknown():
    result = run_app("config", "get", "unknown")
    json = parse_result(result)

    assert result["exit_code"] == 1
    assert json["success"] == False
    assert json["error"]["code"] == "invalid_arguments"


def test_set_client_id():
    result = run_app("config", "set", "client-id", "test")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["success"] == True

    result = run_app("config", "get", "client-id")
    json = parse_result(result)
    assert result["exit_code"] == 0
    assert json["client_id"] == "test"


def test_set_http_port():
    result = run_app("config", "set", "http-port", "6969")
    json = parse_result(result)
    assert result["exit_code"] == 0
    assert json["success"] == True

    result = run_app("config", "get", "http-port")
    json = parse_result(result)
    assert result["exit_code"] == 0
    assert json["http_port"] == 6969


def test_set_http_timeout():
    result = run_app("config", "set", "http-timeout", "69")
    json = parse_result(result)
    assert result["exit_code"] == 0
    assert json["success"] == True

    result = run_app("config", "get", "http-timeout")
    json = parse_result(result)
    assert result["exit_code"] == 0
    assert json["http_timeout"] == 69


def test_set_scopes():
    result = run_app(
        "config",
        "set",
        "scopes",
        "channel:manage:broadcast channel:manage:clips channel:manage:moderators channel:manage:videos",
    )
    json = parse_result(result)
    assert result["exit_code"] == 0
    assert json["success"] == True

    result = run_app("config", "get", "scopes")
    json = parse_result(result)
    assert result["exit_code"] == 0
    assert json["scopes"] == [
        "channel:manage:broadcast",
        "channel:manage:clips",
        "channel:manage:moderators",
        "channel:manage:videos",
    ]


def test_set_invalid_http_port_low():
    result = run_app("config", "set", "http-port", "0")
    json = parse_result(result)

    assert result["exit_code"] == 1
    assert json["success"] == False
    assert json["error"]["code"] == "invalid_arguments"


def test_set_invalid_http_port_high():
    result = run_app("config", "set", "http-port", "65536")
    json = parse_result(result)

    assert result["exit_code"] == 1
    assert json["success"] == False
    assert json["error"]["code"] == "invalid_arguments"


def test_set_invalid_http_timeout():
    result = run_app("config", "set", "http-timeout", "0")
    json = parse_result(result)

    assert result["exit_code"] == 1
    assert json["success"] == False
    assert json["error"]["code"] == "invalid_arguments"


def test_set_unknown():
    result = run_app("config", "set", "unknown", "value")
    json = parse_result(result)

    assert result["exit_code"] == 1
    assert json["success"] == False
    assert json["error"]["code"] == "invalid_arguments"


def test_reset():
    result = run_app("config", "reset")
    json = parse_result(result)

    assert result["exit_code"] == 0
    assert json["success"] == True

    test_get_default_all()
