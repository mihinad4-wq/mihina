"""Запустить после dotnet build. Записывает 30 ответов в указанный JSON-файл."""
import json
import sqlite3
import sys
from pathlib import Path
from urllib import error, request

import check_api as runner

cases = []


def send(path, method, status, body=None):
    data = json.dumps(body).encode() if body is not None else None
    req = request.Request(runner.BASE + path, data=data, method=method,
                          headers={"Content-Type": "application/json"})
    try:
        response = runner.client.open(req, timeout=5)
    except error.HTTPError as exc:
        response = exc
    with response:
        raw = response.read()
        result = json.loads(raw) if raw else None
        assert response.status == status, (path, response.status, raw)
        if status >= 400:
            assert response.headers.get_content_type() == "application/problem+json"
            assert result["status"] == status and result["instance"] == path
            assert result["title"] and result["detail"]
            if status == 400:
                assert result["errors"]
            if status == 500:
                assert result["traceId"] and "SQLite" not in result["detail"]
        if status == 204:
            assert raw == b""
        if status == 201:
            assert response.headers["Location"].endswith(path + "/" + str(result["id"]))
        cases.append(dict(method=method, path=path, request=body, status=status,
                          response=result, location=response.headers.get("Location")))
        return result


def collect(db):
    spec = runner.call("/swagger/v1/swagger.json")["paths"]
    recipe = dict(title="Чай", servings=1, cookingMinutes=5, authorId=1, categoryId=1,
                  ingredients=["Вода", "Чай"], steps=["Заварить"])
    for table, created, updated in [
        ("Authors", {"name": "Анна"}, {"name": "Мария"}),
        ("Categories", {"name": "Напитки"}, {"name": "Чай"}),
        ("Recipes", recipe, dict(recipe, title="Чёрный чай"))
    ]:
        path = "/api/" + table.lower()
        assert path in spec and path + "/{id}" in spec
        assert len(send(path, "GET", 200)) == 5
        # Создаём недоступность таблицы только в БД временного тестового процесса.
        conn = sqlite3.connect(db)
        try:
            conn.execute(f'ALTER TABLE "{table}" RENAME TO "Unavailable"')
            try:
                send(path, "GET", 500)
            finally:
                conn.execute(f'ALTER TABLE "Unavailable" RENAME TO "{table}"')
        finally:
            conn.close()

        assert send(path + "/1", "GET", 200)["id"] == 1
        send(path + "/999", "GET", 404)
        item = send(path, "POST", 201, created)
        url = path + "/" + str(item["id"])
        send(path, "POST", 400, dict(recipe, servings=0) if table == "Recipes" else {"name": ""})
        send(url, "PUT", 204, updated)
        assert all(runner.call(url)[key] == value for key, value in updated.items())
        send(path + "/999", "PUT", 404, updated)
        send(url, "DELETE", 204)
        if table == "Recipes":
            send(url, "DELETE", 404)
        else:
            send(path + "/1", "DELETE", 409)
        assert len(runner.call(path)) == 5
    assert len(cases) == 30


if __name__ == "__main__":
    runner.main(collect)
    Path(sys.argv[1]).write_text(json.dumps(cases, ensure_ascii=False, indent=2), encoding="utf-8")
