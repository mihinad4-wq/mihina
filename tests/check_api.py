"""Запуск после dotnet build. Использует только стандартную библиотеку Python 3."""
import json
import os
from pathlib import Path
import sqlite3
import socket
import subprocess
import tempfile
import time
from urllib import error, request

PROJECT = Path(__file__).resolve().parents[1] / "Cookbook.Api"
with socket.socket() as listener:
    listener.bind(("127.0.0.1", 0))
    BASE = f"http://127.0.0.1:{listener.getsockname()[1]}"
client = request.build_opener(request.ProxyHandler({}))


def call(path, method="GET", body=None, status=200):
    data = json.dumps(body).encode() if body is not None else None
    req = request.Request(BASE + path, data=data, method=method,
                          headers={"Content-Type": "application/json"})
    try:
        response = client.open(req, timeout=5)
    except error.HTTPError as exc:
        response = exc
    with response:
        raw = response.read()
        assert response.status == status, (path, method, response.status, raw[:400])
        if raw and "json" in response.headers.get_content_type():
            result = json.loads(raw)
            if status == 201:
                assert response.headers["Location"] == BASE + path + "/" + str(result["id"])
            return result


def check():
    call("/swagger/index.html")
    paths = call("/swagger/v1/swagger.json")["paths"]
    authors, categories, recipes = "/api/authors", "/api/categories", "/api/recipes"
    for path in (authors, categories, recipes):
        assert {"post", "get"} <= paths[path].keys()
        assert {"put", "delete", "get"} <= paths[path + "/{id}"].keys()
        assert len(call(path)) == 5
        call(path + "/999", status=404)
        call(path + "/999", "DELETE", status=404)

    assert len(call(recipes + "?authorId=3&categoryId=1")) == 1
    assert call(recipes + "/1")["author"] == "Софья Миронова"
    for path in (authors, categories):
        call(path, "POST", {"name": "  "}, 400)
        call(path + "/1", "DELETE", status=409)
        call(path + "/999", "PUT", {"name": "Тест"}, 404)

    author = call(authors, "POST", {"name": "Анна"}, 201)
    category = call(categories, "POST", {"name": "Выпечка"}, 201)
    call(categories, "POST", {"name": " Выпечка "}, 409)
    a = authors + "/" + str(author["id"])
    c = categories + "/" + str(category["id"])
    call(c, "PUT", {"name": call(categories + "/1")["name"]}, 409)
    assert call(c) == category and call(a) == author
    call(a, "PUT", {"name": "Мария"}, 204)
    call(c, "PUT", {"name": "Напитки"}, 204)

    payload = dict(title="Чай", cookingMinutes=5, servings=1, ingredients=["Чай", "Вода"],
                   steps=["Заварить"], authorId=author["id"], categoryId=category["id"])
    for invalid in [dict(servings=0), dict(steps=[" "]), dict(ingredients=[]),
                    dict(authorId=999), dict(categoryId=999)]:
        call(recipes, "POST", {**payload, **invalid}, 400)
    call(recipes + "/999", "PUT", payload, 404)
    recipe = call(recipes, "POST", payload, 201)
    r = recipes + "/" + str(recipe["id"])
    assert call(r) == recipe
    assert recipe["author"] == "Мария" and recipe["category"] == "Напитки"
    for path in (a, c):
        assert call(path)["recipeCount"] == 1
        call(path, "DELETE", status=409)
    call(r, "PUT", dict(payload, title="Чай с мятой", ingredients=["Чай", "Мята"]), 204)
    assert call(r)["ingredients"] == ["Чай", "Мята"]
    for path in (r, a, c):
        call(path, "DELETE", status=204)
        call(path, status=404)
    for path in (authors, categories, recipes):
        assert len(call(path)) == 5


def main(scenario=None):
    with tempfile.TemporaryDirectory() as tmp:
        db = Path(tmp) / "test.db"
        env = dict(os.environ, ASPNETCORE_ENVIRONMENT="Development",
                   ConnectionStrings__Cookbook=f"Data Source={db};Foreign Keys=True",
                   Logging__LogLevel__Default="Critical",
                   **{"Logging__LogLevel__Microsoft.AspNetCore": "Critical"})
        process = subprocess.Popen(
            ["dotnet", "bin/Debug/net8.0/Cookbook.Api.dll", "--urls", BASE],
            cwd=PROJECT, env=env)
        try:
            for _ in range(100):
                if process.poll() is not None:
                    raise RuntimeError("API не запустился")
                try:
                    if db.exists():
                        call("/swagger/index.html")
                        break
                except error.URLError:
                    pass
                time.sleep(0.2)
            else:
                raise TimeoutError("API не отвечает")
            if scenario is None:
                check()
            else:
                scenario(db)
            connection = sqlite3.connect(db)
            try:
                assert not connection.execute("PRAGMA foreign_key_check").fetchall()
            finally:
                connection.close()
            print("OK: Swagger, CRUD, validation, foreign keys")
        finally:
            if process.poll() is None:
                process.terminate()
            process.wait()


if __name__ == "__main__":
    main()
