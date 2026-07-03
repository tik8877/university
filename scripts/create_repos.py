"""
Создаёт по одному репозиторию на каждого студента внутри группы курса.
- студент -> Developer
- заказчик -> Maintainer
Идемпотентно: повторный запуск не создаёт дубликаты и не ломает существующие
проекты, только докручивает права/недостающие настройки.

Запуск:
    python create_repos.py students.csv
"""
import csv
import re
import sys

import gitlab

from gitlab_common import get_gl, get_course_group, find_user_by_username, find_project_in_group

DEVELOPER = gitlab.const.AccessLevel.DEVELOPER
MAINTAINER = gitlab.const.AccessLevel.MAINTAINER


def slugify(username: str) -> str:
    """Путь проекта = логин студента на GitLab (уже валиден как slug)."""
    return re.sub(r"[^a-zA-Z0-9_.\-]", "-", username).strip("-")


def ensure_member(project, user, level):
    try:
        member = project.members.get(user.id)
        if member.access_level != level:
            member.access_level = level
            member.save()
            print(f"  [~] обновлён уровень доступа {user.username} -> {level}")
        return
    except gitlab.exceptions.GitlabGetError:
        pass
    project.members.create({"user_id": user.id, "access_level": level})
    print(f"  [+] добавлен участник {user.username} (level={level})")


def main(csv_path: str):
    gl = get_gl()
    group = get_course_group(gl)
    customer_username = _require_env("CUSTOMER_USERNAME")
    customer = find_user_by_username(gl, customer_username)
    if customer is None:
        sys.exit(f"Пользователь-заказчик '{customer_username}' не найден на GitLab")

    with open(csv_path, newline="", encoding="utf-8") as f:
        reader = csv.DictReader(f)
        for row in reader:
            full_name = row["full_name"].strip()
            username = row["gitlab_username"].strip()
            student_id = row["student_id"].strip()
            path = slugify(username)

            student = find_user_by_username(gl, username)
            if student is None:
                print(f"[!] {full_name} ({username}): нет учётной записи на GitLab — пропуск")
                continue

            project = find_project_in_group(group, path)
            if project is None:
                project = gl.projects.create({
                    "name": f"{student_id} — {full_name}",
                    "path": path,
                    "namespace_id": group.id,
                    "visibility": "private",
                    "initialize_with_readme": True,
                })
                print(f"[+] создан репозиторий {project.path_with_namespace}")
            else:
                print(f"[=] репозиторий уже существует: {project.path_with_namespace}")

            ensure_member(project, student, DEVELOPER)
            ensure_member(project, customer, MAINTAINER)


def _require_env(name):
    import os
    val = os.environ.get(name)
    if not val:
        sys.exit(f"Задайте переменную окружения {name}")
    return val


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit("Использование: python create_repos.py students.csv")
    main(sys.argv[1])
