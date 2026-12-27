import subprocess
from pathlib import Path
import json

APP_PATH = Path("../bin/Debug/net11.0-windows/TwitchCredentialManager.exe").resolve()


def run_app(*args):
    result = subprocess.run(
        [str(APP_PATH), *args], capture_output=True, text=True, check=False
    )

    return {
        "exit_code": result.returncode,
        "stdout": result.stdout,
        "stderr": result.stderr,
    }


def parse_result(result):
    if result["exit_code"] == 0:
        return json.loads(result["stdout"])
    else:
        return json.loads(result["stderr"])
