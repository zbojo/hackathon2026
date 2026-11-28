#!/usr/bin/env bash
# Creates the Azure resources for the app and connects GitHub Actions to Azure.
# Names and the DB password come from .azure.local.env in the repo root (never committed).
# Safe to re-run: existing resources are kept and only their settings are re-applied.
set -euo pipefail

cd "$(dirname "$0")/.."
set -a
. ./.azure.local.env
set +a

GITHUB_REPO="zbojo/hackathon2026"
API_APP="ca-hackathon2026-api"
WEB_APP="ca-hackathon2026-web"
# Temporary image so the apps can exist before CI pushes the real ones.
PLACEHOLDER_IMAGE="mcr.microsoft.com/k8se/quickstart:latest"

step() { printf '\n==> %s\n' "$1"; }

step "Azure CLI extension for Container Apps"
az extension add --name containerapp --upgrade --yes --only-show-errors

step "Resource group $AZ_RESOURCE_GROUP ($AZ_LOCATION)"
az group create -n "$AZ_RESOURCE_GROUP" -l "$AZ_LOCATION" -o none

step "PostgreSQL server $AZ_PG_SERVER (takes 5-10 minutes)"
if az postgres flexible-server show -g "$AZ_RESOURCE_GROUP" -n "$AZ_PG_SERVER" -o none 2>/dev/null; then
  echo "already exists"
else
  # The firewall rule is added in its own step: adding it during create can hang the CLI.
  az postgres flexible-server create \
    -g "$AZ_RESOURCE_GROUP" -n "$AZ_PG_SERVER" -l "$AZ_LOCATION" \
    --tier Burstable --sku-name Standard_B1ms --storage-size 32 --version 17 \
    --admin-user "$AZ_PG_ADMIN" --admin-password "$AZ_PG_PASSWORD" \
    --public-access None --yes -o none
fi

step "Firewall: allow Azure services (Container Apps) to reach PostgreSQL"
# The 0.0.0.0 - 0.0.0.0 range is Azure's special value for "any Azure service", not the whole internet.
if ! az postgres flexible-server firewall-rule show -g "$AZ_RESOURCE_GROUP" -s "$AZ_PG_SERVER" -n allow-azure-services -o none 2>/dev/null; then
  az postgres flexible-server firewall-rule create -g "$AZ_RESOURCE_GROUP" -s "$AZ_PG_SERVER" \
    -n allow-azure-services --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0 -o none
fi

step "Database $AZ_PG_DATABASE"
if ! az postgres flexible-server db show -g "$AZ_RESOURCE_GROUP" -s "$AZ_PG_SERVER" -n "$AZ_PG_DATABASE" -o none 2>/dev/null; then
  az postgres flexible-server db create -g "$AZ_RESOURCE_GROUP" -s "$AZ_PG_SERVER" -n "$AZ_PG_DATABASE" -o none
fi
PG_HOST=$(az postgres flexible-server show -g "$AZ_RESOURCE_GROUP" -n "$AZ_PG_SERVER" --query fullyQualifiedDomainName -o tsv)
DB_CONNECTION="Host=$PG_HOST;Port=5432;Database=$AZ_PG_DATABASE;Username=$AZ_PG_ADMIN;Password=$AZ_PG_PASSWORD;SSL Mode=Require"

step "Container Apps environment $AZ_CAE"
ENV_MODE=$(az containerapp env show -g "$AZ_RESOURCE_GROUP" -n "$AZ_CAE" --query properties.environmentMode -o tsv 2>/dev/null || true)
# Express mode (the newer CLI default) does not allow plain HTTP between apps, which the web -> api proxy relies on.
if [ "$ENV_MODE" = "Express" ]; then
  echo "existing environment is in Express mode; recreating it in WorkloadProfiles mode"
  az containerapp env delete -g "$AZ_RESOURCE_GROUP" -n "$AZ_CAE" --yes -o none
  ENV_MODE=""
fi
if [ -z "$ENV_MODE" ]; then
  az containerapp env create -g "$AZ_RESOURCE_GROUP" -n "$AZ_CAE" -l "$AZ_LOCATION" \
    --environment-mode WorkloadProfiles --logs-destination log-analytics -o none
fi

step "API app $API_APP (internal only, reachable from the web app)"
if ! az containerapp show -g "$AZ_RESOURCE_GROUP" -n "$API_APP" -o none 2>/dev/null; then
  az containerapp create -g "$AZ_RESOURCE_GROUP" -n "$API_APP" --environment "$AZ_CAE" \
    --image "$PLACEHOLDER_IMAGE" --ingress internal --target-port 8080 --allow-insecure \
    --min-replicas 0 --max-replicas 1 --cpu 0.25 --memory 0.5Gi -o none
fi
az containerapp secret set -g "$AZ_RESOURCE_GROUP" -n "$API_APP" \
  --secrets "db-connection=$DB_CONNECTION" -o none
az containerapp update -g "$AZ_RESOURCE_GROUP" -n "$API_APP" \
  --set-env-vars "ASPNETCORE_ENVIRONMENT=Production" "ConnectionStrings__Database=secretref:db-connection" -o none

step "Web app $WEB_APP (public)"
if ! az containerapp show -g "$AZ_RESOURCE_GROUP" -n "$WEB_APP" -o none 2>/dev/null; then
  az containerapp create -g "$AZ_RESOURCE_GROUP" -n "$WEB_APP" --environment "$AZ_CAE" \
    --image "$PLACEHOLDER_IMAGE" --ingress external --target-port 80 \
    --min-replicas 0 --max-replicas 1 --cpu 0.25 --memory 0.5Gi -o none
fi
az containerapp update -g "$AZ_RESOURCE_GROUP" -n "$WEB_APP" \
  --set-env-vars "API_URL=http://$API_APP" -o none

step "GitHub Actions login to Azure (OIDC, no stored passwords)"
SUBSCRIPTION_ID=$(az account show --query id -o tsv)
TENANT_ID=$(az account show --query tenantId -o tsv)
APP_ID=$(az ad app list --display-name "github-hackathon2026" --query "[?displayName=='github-hackathon2026'].appId | [0]" -o tsv)
if [ -z "$APP_ID" ]; then
  APP_ID=$(az ad app create --display-name "github-hackathon2026" --query appId -o tsv)
fi
az ad sp show --id "$APP_ID" -o none 2>/dev/null || az ad sp create --id "$APP_ID" -o none
# GitHub puts numeric owner and repo IDs into the OIDC subject: repo:<owner>@<ownerId>/<repo>@<repoId>:ref:...
OIDC_SUBJECT=$(gh api "repos/$GITHUB_REPO" --jq '"repo:\(.owner.login)@\(.owner.id)/\(.name)@\(.id):ref:refs/heads/main"')
CREDENTIAL="{
  \"name\": \"github-main\",
  \"issuer\": \"https://token.actions.githubusercontent.com\",
  \"subject\": \"$OIDC_SUBJECT\",
  \"audiences\": [\"api://AzureADTokenExchange\"]
}"
if az ad app federated-credential list --id "$APP_ID" --query "[?name=='github-main']" -o tsv | grep -q .; then
  az ad app federated-credential update --id "$APP_ID" --federated-credential-id github-main --parameters "$CREDENTIAL" -o none
else
  az ad app federated-credential create --id "$APP_ID" --parameters "$CREDENTIAL" -o none
fi
az role assignment create --assignee "$APP_ID" --role Contributor \
  --scope "/subscriptions/$SUBSCRIPTION_ID/resourceGroups/$AZ_RESOURCE_GROUP" -o none 2>/dev/null || true

step "GitHub repository secrets"
gh secret set AZURE_CLIENT_ID --repo "$GITHUB_REPO" --body "$APP_ID"
gh secret set AZURE_TENANT_ID --repo "$GITHUB_REPO" --body "$TENANT_ID"
gh secret set AZURE_SUBSCRIPTION_ID --repo "$GITHUB_REPO" --body "$SUBSCRIPTION_ID"

WEB_URL=$(az containerapp show -g "$AZ_RESOURCE_GROUP" -n "$WEB_APP" --query properties.configuration.ingress.fqdn -o tsv)
step "Done. Public URL: https://$WEB_URL"
