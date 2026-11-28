#!/usr/bin/env bash
# Stores PERUN_API_KEY from .env as a Container App secret and points the API at it.
# The key is read from .env and never printed.
set -euo pipefail

cd "$(dirname "$0")/.."
set -a
. ./.env
set +a

if [ -z "${PERUN_API_KEY:-}" ]; then
  echo "PERUN_API_KEY is not set in .env" >&2
  exit 1
fi

az containerapp secret set -g rg-hackathon2026 -n ca-hackathon2026-api \
  --secrets "perun-api-key=$PERUN_API_KEY" -o none
az containerapp update -g rg-hackathon2026 -n ca-hackathon2026-api \
  --set-env-vars "Perun__ApiKey=secretref:perun-api-key" -o none

echo "PERUN key stored; the API restarts in about a minute."
