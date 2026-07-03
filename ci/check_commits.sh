#!/usr/bin/env bash
# Отклоняет merge request, если ветка сдачи содержит менее двух коммитов
# относительно целевой ветки (п.4.5 ТЗ).
set -euo pipefail

TARGET="${CI_MERGE_REQUEST_TARGET_BRANCH_NAME:-main}"

git fetch origin "$TARGET" --depth=100

COMMIT_COUNT=$(git rev-list --count "origin/${TARGET}..HEAD")
echo "Коммитов в ветке сдачи относительно ${TARGET}: ${COMMIT_COUNT}"

if [ "$COMMIT_COUNT" -lt 4 ]; then
  echo "ОШИБКА: сдача одним коммитом запрещена. Нужно минимум 4 коммита."
  exit 1
fi

echo "OK: оформление сдачи корректно."
