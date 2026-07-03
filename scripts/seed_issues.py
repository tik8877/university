"""
Наполняет каждый репозиторий студента одинаковым набором issues
из issues_template.yaml. Идемпотентно: issue с таким же title повторно
не создаётся.

Запуск:
    python seed_issues.py issues_template.yaml
"""
import sys

import yaml

from gitlab_common import get_gl, get_course_group


def main(template_path: str):
    with open(template_path, encoding="utf-8") as f:
        template = yaml.safe_load(f)
    issues = sorted(template["issues"], key=lambda i: i["order"])

    gl = get_gl()
    group = get_course_group(gl)

    for project in group.projects.list(iterator=True, include_subgroups=False):
        full_project = gl.projects.get(project.id)  # полный объект, не GroupProject
        existing_titles = {i.title for i in full_project.issues.list(iterator=True)}
        print(f"[{full_project.path_with_namespace}]")
        for issue in issues:
            if issue["title"] in existing_titles:
                print(f"  [=] уже есть: {issue['title']}")
                continue
            full_project.issues.create({
                "title": issue["title"],
                "description": issue.get("description", ""),
                "labels": ",".join(issue.get("labels", [])),
            })
            print(f"  [+] создан issue: {issue['title']}")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit("Использование: python seed_issues.py issues_template.yaml")
    main(sys.argv[1])
