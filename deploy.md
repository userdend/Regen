# Regen Production Deployment

This guide deploys Regen to a Linux VPS using Docker Compose.

## 1. Production files

Your deployment directory should contain:

``` text
Regen/
├── Dockerfile.prod
├── docker-compose.prod.yml
├── Caddyfile.prod
├── .env
├── deploy.sh
├── Regen.csproj
└── ...
```

The names in `deploy.sh` can be changed through the `COMPOSE_FILE` and
`ENV_FILE` variables if your filenames differ.

## 2. VPS prerequisites

Install and verify:

-   Docker Engine
-   Docker Compose plugin (`docker compose`)
-   Git
-   A domain or subdomain pointing to the VPS public IP
-   Firewall rules allowing inbound TCP ports 80 and 443

You do not need Node.js, Yarn, or the .NET SDK installed on the VPS.
Your Dockerfile builds the frontend and .NET application inside Docker.

Check the installation:

``` bash
docker --version
docker compose version
git --version
```

## 3. Configure environment variables

Create the production `.env` file in the same directory as
`docker-compose.prod.yml`.

Example:

``` dotenv
POSTGRES_DB=regen
POSTGRES_USER=regen
POSTGRES_PASSWORD=replace-with-a-strong-database-password

GOOGLE_CLIENT_ID=your-google-client-id
GOOGLE_CLIENT_SECRET=your-google-client-secret
ADMIN_GOOGLE_ID=your-admin-google-id

OPENAI_APIKEY=your-openai-api-key
CREDIT_CLAIM_KEY=your-credit-claim-key

STRIPE_SECRET_KEY=your-stripe-secret-key
WEBHOOK_SECRET_KEY=your-stripe-webhook-secret

IPINFO_TOKEN=your-ipinfo-token

SEQ_ADMIN_PASSWORD=replace-with-a-strong-seq-password
```

Use your actual production credentials. Do not commit `.env` to Git.

Restrict access to the file:

``` bash
chmod 600 .env
```

**Important:** Your Compose file currently hardcodes the PostgreSQL
container's user and database as `regen`, while the web connection
string uses `${POSTGRES_USER}` and `${POSTGRES_DB}`. Keep those two
`.env` values set to `regen` unless you also update the PostgreSQL
service configuration.

Validate the resolved Compose configuration:

``` bash
docker compose -f docker-compose.prod.yml config --quiet
```

## 4. Configure Caddy

Your `Caddyfile.prod` should use your actual production hostname and
forward requests to the web container on port `8080`.

For example:

``` caddyfile
regen.example.com {
    reverse_proxy web:8080
}
```

Replace `regen.example.com` with your real domain.

Caddy automatically obtains and renews HTTPS certificates when DNS
points to the VPS and ports 80 and 443 are reachable.

Do not publish the web container's port 8080 to the public host. Your
Compose configuration correctly uses `expose`, allowing Caddy to reach
it over the internal Docker network.

## 5. First deployment

Clone your repository into the deployment directory:

``` bash
git clone YOUR_REPOSITORY_URL /var/www/Regen
cd /var/www/Regen
```

Create `.env`, configure `Caddyfile.prod`, and ensure your production
Compose file and Dockerfile are present.

Make the deployment script executable:

``` bash
chmod +x deploy.sh
```

Run:

``` bash
./deploy.sh
```

The script builds the web image, starts PostgreSQL and Seq, waits for
PostgreSQL to become ready, executes the EF Core migration bundle, and
then starts the web application and Caddy.

## 6. Subsequent deployments

After pushing your changes to Git, update the VPS:

``` bash
git pull --ff-only
./deploy.sh
```

Alternatively, let the script perform the pull:

``` bash
./deploy.sh --pull
```

The script deploys the code currently checked out in the repository. It
does not automatically choose a Git branch.

## 7. Useful Docker commands

View running containers:

``` bash
docker compose -f docker-compose.prod.yml ps
```

Follow application logs:

``` bash
docker compose -f docker-compose.prod.yml logs -f web
```

Follow Caddy logs:

``` bash
docker compose -f docker-compose.prod.yml logs -f caddy
```

Follow PostgreSQL logs:

``` bash
docker compose -f docker-compose.prod.yml logs -f db
```

Follow Seq logs:

``` bash
docker compose -f docker-compose.prod.yml logs -f seq
```

Restart the application:

``` bash
docker compose -f docker-compose.prod.yml restart web
```

Stop the stack without deleting persistent data:

``` bash
docker compose -f docker-compose.prod.yml down
```

**Do not use `docker compose down -v` for routine deployments.** The
`-v` option deletes named volumes, including your PostgreSQL data.

## 8. Database backup

Before risky database changes, create a backup:

``` bash
mkdir -p backups

docker compose -f docker-compose.prod.yml exec -T db \
  pg_dump -U regen -d regen \
  > "backups/regen-$(date +%Y%m%d-%H%M%S).sql"
```

Check that the backup file is non-empty:

``` bash
ls -lh backups/
```

Keep backups somewhere outside the VPS as well. A Docker volume is
persistent storage, not a backup.

## 9. Troubleshooting

### Check container status

``` bash
docker compose -f docker-compose.prod.yml ps -a
```

### Inspect application errors

``` bash
docker compose -f docker-compose.prod.yml logs --tail=200 web
```

### Rebuild without using cached layers

``` bash
docker compose -f docker-compose.prod.yml build --no-cache web
```

Then rerun:

``` bash
./deploy.sh
```

### Check PostgreSQL readiness

``` bash
docker compose -f docker-compose.prod.yml exec db \
  pg_isready -U regen -d regen
```

### Check Caddy configuration and logs

``` bash
docker compose -f docker-compose.prod.yml logs --tail=200 caddy
```

### Check whether ports are listening

``` bash
sudo ss -tulpn | grep -E ':80|:443'
```

## 10. Important deployment notes

-   The frontend is built in the `node:24` build stage. Node and Yarn
    are not required on the VPS host.
-   The .NET application is published using the .NET 10 SDK and runs
    using the .NET 10 ASP.NET runtime image.
-   The EF Core migration bundle is generated during the Docker build
    and executed as a separate one-off container before the web
    application is started.
-   PostgreSQL data is stored in the `regen-postgres-data` named volume.
-   Seq data is stored in the `seq-data` named volume.
-   Caddy certificates and configuration data persist in `caddy-data`
    and `caddy-config`.
-   Your current Compose file does not publish Seq's UI port. It remains
    internal to the Docker network unless you deliberately add access.
-   Database migrations can be destructive. Review migration changes and
    back up important data before deploying them.
