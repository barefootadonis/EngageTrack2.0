#!/usr/bin/env bash
set -euo pipefail

seed_file=/etc/secrets/engagetrack.sql
if [[ ! -s "$seed_file" ]]; then
    echo 'Add the demo SQL export as a Render secret file named engagetrack.sql.' >&2
    exit 1
fi

# Each container start loads a fresh copy of the demo database.
db_dir=$(mktemp -d /tmp/engagetrack-db.XXXXXX)
db_socket="$db_dir/mysql.sock"
chown mysql:mysql "$db_dir"

# Match the case-insensitive table names in the Windows MySQL export.
mariadb-install-db --no-defaults --user=mysql --datadir="$db_dir" \
    --auth-root-authentication-method=socket --lower-case-table-names=1 \
    --skip-test-db

mariadbd --no-defaults --user=mysql --datadir="$db_dir" \
    --socket="$db_socket" --pid-file="$db_dir/mysql.pid" \
    --bind-address=127.0.0.1 --port=3306 --skip-name-resolve \
    --lower-case-table-names=1 --max-connections=12 \
    --innodb-buffer-pool-size=32M --aria-pagecache-buffer-size=8M \
    --key-buffer-size=8M --performance-schema=OFF &
db_pid=$!
app_pid=''

stop_services() {
    if [[ -n "$app_pid" ]]; then
        kill -TERM "$app_pid" 2>/dev/null || true
        wait "$app_pid" 2>/dev/null || true
    fi
    kill -TERM "$db_pid" 2>/dev/null || true
    wait "$db_pid" 2>/dev/null || true
}
trap stop_services EXIT
trap 'exit 143' TERM
trap 'exit 130' INT

db_admin() {
    mariadb --no-defaults --protocol=socket --socket="$db_socket" --user=root "$@"
}

for attempt in {1..60}; do
    if db_admin --execute='SELECT 1' >/dev/null 2>&1; then
        break
    fi
    if ! kill -0 "$db_pid" 2>/dev/null; then
        echo 'MariaDB exited during startup.' >&2
        exit 1
    fi
    sleep 1
done

db_password=$(openssl rand -hex 24)
db_admin <<SQL
CREATE DATABASE engagetrack CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
CREATE USER 'engagetrack_app'@'127.0.0.1' IDENTIFIED BY '$db_password';
GRANT ALL PRIVILEGES ON engagetrack.* TO 'engagetrack_app'@'127.0.0.1';
SQL

db_client() {
    MYSQL_PWD="$db_password" mariadb --no-defaults --protocol=tcp \
        --host=127.0.0.1 --port=3306 --user=engagetrack_app \
        --database=engagetrack --default-character-set=utf8mb4 "$@"
}

db_client --binary-mode < "$seed_file"
db_client --execute='SELECT UserId FROM Users LIMIT 0; SELECT GroupId FROM Groups LIMIT 0;'
echo 'EngageTrack demo database imported.'

export DOTNET_ENVIRONMENT=Production
export ASPNETCORE_ENVIRONMENT=Production
export ASPNETCORE_URLS="http://0.0.0.0:${PORT:-10000}"
export ConnectionStrings__DefaultConnectionMySQL="Server=127.0.0.1;Port=3306;Database=engagetrack;User ID=engagetrack_app;Password=$db_password;SslMode=Disabled;MaximumPoolSize=8;"

runuser -u app -- dotnet EngageTrack.dll &
app_pid=$!
wait -n "$app_pid" "$db_pid"
