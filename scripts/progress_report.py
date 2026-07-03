"""
Обходит все репозитории студентов в группе курса и строит сводную таблицу
прогресса: строки — студенты, столбцы — задания, в ячейках — статус.

Статус ячейки:
  ✅  issue закрыт (задание принято)
  🔀  есть открытый/смёрженный MR, issue ещё открыт (сдано, на проверке)
  ⬜  ничего не сдано

Запуск:
    python progress_report.py issues_template.yaml progress.md

Можно поставить по расписанию (cron / GitLab CI scheduled pipeline),
чтобы progress.md обновлялся автоматически и публиковался, например,
через GitLab Pages служебного репозитория.
"""
import sys

import yaml

from gitlab_common import get_gl, get_course_group


def student_label(project):
    # ожидаем имя проекта вида "ТС-008 — Иванов Иван Иванович"
    return project.name


def cell_status(project, issue_title):
    issues = project.issues.list(search=issue_title, iterator=True)
    issue = next((i for i in issues if i.title == issue_title), None)
    if issue is None:
        return "❔"
    if issue.state == "closed":
        return "✅"
    mrs = project.mergerequests.list(iterator=True)
    if any(str(issue.iid) in (mr.description or "") or f"#{issue.iid}" in (mr.title or "") for mr in mrs):
        return "🔀"
    return "⬜"


def main(template_path: str, out_path: str):
    with open(template_path, encoding="utf-8") as f:
        template = yaml.safe_load(f)
    issues = sorted(template["issues"], key=lambda i: i["order"])
    titles = [i["title"] for i in issues]

    gl = get_gl()
    group = get_course_group(gl)

    rows = []
    for gp in group.projects.list(iterator=True, include_subgroups=False):
        project = gl.projects.get(gp.id)
        row = [student_label(project)] + [cell_status(project, t) for t in titles]
        rows.append(row)

    header = "| Студент | " + " | ".join(f"ЛР{i+1}" for i in range(len(titles))) + " |"
    sep = "|---" * (len(titles) + 1) + "|"
    lines = [header, sep]
    for row in rows:
        lines.append("| " + " | ".join(row) + " |")

    with open(out_path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")
    print(f"Готово: {out_path}")


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit("Использование: python progress_report.py issues_template.yaml progress.md")
    main(sys.argv[1], sys.argv[2])
