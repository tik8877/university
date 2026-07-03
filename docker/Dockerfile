# Образ для CI-проверок лабораторных работ.
# База — официальный образ ruby, доукомплектован Rails и клиентом MySQL.
# Образ спроектирован расширяемым: добавляйте пакеты по мере появления
# требований новых лабораторных (см. открытый вопрос №5 ТЗ).

FROM ruby:3.3-slim

ENV LANG=C.UTF-8 \
    BUNDLE_PATH=/usr/local/bundle \
    RAILS_ENV=test

RUN apt-get update && apt-get install -y --no-install-recommends \
        build-essential \
        git \
        default-mysql-client \
        default-libmysqlclient-dev \
        pkg-config \
        curl \
    && rm -rf /var/lib/apt/lists/*

# Rails и общие гемы для проверок/автотестов лабораторных
RUN gem install --no-document \
        rails \
        mysql2 \
        rspec \
        rubocop

WORKDIR /workspace

# В CI (.gitlab-ci.yml) в этот каталог будет смонтирован/склонирован
# репозиторий студента, дальше runner выполняет rspec / rubocop и т.д.
