#!/usr/bin/env bash
set -Eeuo pipefail

# Run this script from anywhere; all paths are resolved relative to the script.
SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

COMPOSE_FILE="${COMPOSE_FILE:-docker-compose.prod.yml}"
ENV_FILE="${ENV_FILE:-.env}"
DB_WAIT_SECONDS="${DB_WAIT_SECONDS:-90}"

log() {
    printf '\n[%s] %s\n' "$(date '+%Y-%m-%d %H:%M:%S')" "$*"
}

fail() {
    printf '\nERROR: %s\n' "$*" >&2
    exit 1
}

usage() {
    cat <<'EOF'
Usage:
  ./deploy.sh
  ./deploy.sh --pull

Options:
  --pull    Run `git pull --ff-only` before deploying the current branch.

Environment overrides:
  COMPOSE_FILE       Compose filename (default: docker-compose.prod.yml)
  ENV_FILE           Environment file to check (default: .env)
  DB_WAIT_SECONDS    PostgreSQL readiness timeout (default: 90)
EOF
}

PULL_CHANGES=false

while (($#)); do
    case "$1" in
        --pull)
            PULL_CHANGES=true
            ;;
        -h|--help)
            usage
            exit 0
            ;;
        *)
            usage
            fail "Unknown argument: $1"
            ;;
    esac
    shift
done

command -v docker >/dev/null 2>&1 || fail "Docker is not installed or not in PATH."
docker compose version >/dev/null 2>&1 || fail "Docker Compose plugin is unavailable."

[[ -f "$COMPOSE_FILE" ]] || fail "Compose file not found: $COMPOSE_FILE"
[[ -f "$ENV_FILE" ]] || fail "Environment file not found: $ENV_FILE"
[[ -f "Dockerfile.prod" ]] || fail "Dockerfile.prod not found."
[[ -f "Caddyfile.prod" ]] || fail "Caddyfile.prod not found."

if [[ "$PULL_CHANGES" == true ]]; then
    command -v git >/dev/null 2>&1 || fail "Git is required for --pull."
    git rev-parse --is-inside-work-tree >/dev/null 2>&1 || fail "This directory is not a Git repository."

    log "Pulling latest changes (fast-forward only)..."
    git pull --ff-only
fi

dc() {
    docker compose --env-file "$ENV_FILE" -f "$COMPOSE_FILE" "$@"
}

log "Validating Docker Compose configuration..."
dc config --quiet

log "Building production web image..."
dc build web

log "Starting PostgreSQL and Seq..."
dc up -d db seq

log "Waiting for PostgreSQL to become ready..."
deadline=$((SECONDS + DB_WAIT_SECONDS))

until dc exec -T db pg_isready -U regen -d regen >/dev/null 2>&1; do
    if (( SECONDS >= deadline )); then
        dc logs --tail=100 db || true
        fail "PostgreSQL did not become ready within ${DB_WAIT_SECONDS} seconds."
    fi
    sleep 3
done

log "PostgreSQL is ready."

log "Running EF Core migration bundle..."
# Override the image ENTRYPOINT so Docker executes /app/efbundle directly,
# rather than passing it as an argument to `dotnet Regen.dll`.
dc run --rm --no-deps --entrypoint /app/efbundle web

log "Starting/updating the web application and Caddy..."
dc up -d --no-build web caddy

log "Deployment completed. Current container status:"
dc ps

log "Recent web application logs:"
dc logs --tail=40 web || true

printf '\nDeployment finished successfully.\n'
