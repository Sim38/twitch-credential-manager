from helper import run_app
from helper import parse_result


def test_get_all():
    result = run_app("config", "get")
    json = parse_result(result["stdout"])

    assert "lcdifqy2pf6zklxwl0hlxdk1cb90oa" in json["client_id"]
    assert json["http_port"] == 6967
    assert json["http_timeout"] == 60


def test_get_default_client_id():
    result = run_app("config", "get", "client_id")

    assert "lcdifqy2pf6zklxwl0hlxdk1cb90oa" in result["stdout"]


def test_get_default_http_port():
    result = run_app("config", "get", "http_port")

    assert "6967" in result["stdout"]


def test_get_default_http_timeout():
    result = run_app("config", "get", "http_timeout")

    assert "60" in result["stdout"] != None


def test_set_client_id():
    result = run_app("config", "set", "client_id", "test")
    assert "success" in result["stdout"]

    result = run_app("config", "get", "client_id")
    assert "test" in result["stdout"]


def test_set_http_port():
    result = run_app("config", "set", "http_port", "6969")
    assert "success" in result["stdout"]

    result = run_app("config", "get", "http_port")
    assert "6969" in result["stdout"]


def test_set_http_timeout():
    result = run_app("config", "set", "http_timeout", "69")
    assert "success" in result["stdout"]

    result = run_app("config", "get", "http_timeout")
    assert "69" in result["stdout"]


def test_reset():
    result = run_app("config", "reset")

    assert result["exit_code"] == 0
    assert "success" in result["stdout"]

    test_get_all()
