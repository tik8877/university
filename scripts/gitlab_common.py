"""
Общие функции для скриптов автоматизации курса.
Аутентификация — через переменные окружения (см. .env.example):
  GITLAB_URL, GITLAB_TOKEN, COURSE_GROUP_PATH, CUSTOMER_USERNAME
"""
import os
import sys
import gitlab


def get_gl():
    url = os.environ.get("GITLAB_URL")
    token = os.environ.get("GITLAB_TOKEN")
    if not url or not token:
        sys.exit("Задайте GITLAB_URL и GITLAB_TOKEN (см. .env.example)")
    gl = gitlab.Gitlab(url, private_token=token)
    gl.auth()
    return gl


def get_course_group(gl):
    path = os.environ.get("COURSE_GROUP_PATH")
    if not path:
        sys.exit("Задайте COURSE_GROUP_PATH (namespace группы курса)")
    try:
        return gl.groups.get(path)
    except gitlab.exceptions.GitlabGetError:
        sys.exit(f"Группа '{path}' не найдена или нет доступа")


def find_user_by_username(gl, username):
    users = gl.users.list(username=username)
    if not users:
        return None
    return users[0]


def find_project_in_group(group, path):
    """Идемпотентный поиск: ищем проект с таким path среди уже созданных."""
    for p in group.projects.list(iterator=True, include_subgroups=False):
        if p.path == path:
            return p
    return None
