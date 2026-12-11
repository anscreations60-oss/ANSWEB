# Deploying TheatreAds to an OCI Compute Instance with PostgreSQL via GitHub Actions

This guide explains how to deploy the **Theatre Advertising Booking & Enquiry Portal** automatically from GitHub (`main` branch) to an **Oracle Cloud Infrastructure (OCI) Compute VM** backed by **PostgreSQL** (`postgres:16-alpine` or an external OCI Managed PostgreSQL database).

The workflow builds both the React frontend and ASP.NET Core 8 Web API on GitHub (`ubuntu-latest`), then deploys over SSH with Docker Compose while preserving uploaded images (`wwwroot/uploads/`), DataProtection keys (`App_Data/`), and PostgreSQL storage (`postgres_data`).

---

## 1. Prepare Your OCI Compute Instance (One-Time Setup)

1. **Create / use an OCI Compute VM** (Ubuntu 22.04/24.04 or Oracle Linux 8/9).
   - Works natively on **both ARM64 (`VM.Standard.A1.Flex` Always Free)** and **AMD64/x86_64 (`VM.Standard.E2.1.Micro` / `E4.Flex`)** because both `.NET 8` runtime and `postgres:16-alpine` provide multi-arch images.
2. **Open OCI VCN Security List Ports:**
   - **OCI Console → Networking → Virtual Cloud Networks → Your VCN → Security Lists → Default Security List → Add Ingress Rules**:
     - Source CIDR: `0.0.0.0/0`, IP Protocol: `TCP`, Destination Port Range: `80` (and `443` if configuring HTTPS via Nginx).
     - Ensure SSH (`22`) is allowed.
3. **Run the bootstrap script on your OCI VM:**
   ```bash
   ssh -i /path/to/oci-private-key ubuntu@YOUR_OCI_PUBLIC_IP
   sudo bash setup-oci.sh /opt/theatreads 80
   ```
   (Copy [`deploy/oci/setup-oci.sh`](../deploy/oci/setup-oci.sh) to the VM first; it installs Docker + Docker Compose plugin, opens OS firewall ports, and creates `/opt/theatreads`.)

---

## 2. Configure GitHub Secrets & Variables

In your GitHub repository (`https://github.com/anscreations60-oss/ANSWEB`), go to:
**Settings → Secrets and variables → Actions**

### A. Repository Secrets (`Secrets` tab → `New repository secret`)

| Secret Name | Required | Example / Format | Notes |
|---|---|---|---|
| `OCI_HOST` | Yes | `129.154.xxx.xxx` | Public IP address (or DNS hostname) of your OCI Compute instance |
| `OCI_USER` | Yes | `ubuntu` or `opc` | SSH username on OCI (`ubuntu` for Ubuntu, `opc` for Oracle Linux) |
| `OCI_SSH_KEY` | Yes | `-----BEGIN OPENSSH PRIVATE KEY----- ...` | Full contents of the private SSH key paired with your OCI instance's authorized public key |
| `JWT_KEY` | Yes | `64+ char random hex/alphanumeric string` | Strong secret for signing JWT login tokens (e.g. `openssl rand -hex 32`) |
| `POSTGRES_PASSWORD` | Yes* | `StrongPgPass2026!` | Password for the PostgreSQL user (*avoid `$` or quotes*; required unless providing `DB_CONNECTION_STRING`) |
| `DB_CONNECTION_STRING` | Optional | `Host=pg-host;Port=5432;Database=theatreads;Username=...;Password=...;SSL Mode=Require` | Leave unset to use the built-in `postgres:16-alpine` container. Set only if connecting to external PostgreSQL / OCI Database with PostgreSQL |

### B. Repository Variables (`Variables` tab → `New repository variable`)

| Variable Name | Required | Default | Example / Notes |
|---|---|---|---|
| `OCI_DEPLOY_ENABLED` | Optional | `true` | Enabled by default on `main`; set to `false` only to pause OCI deployments |
| `OCI_APP_DIR` | Optional | `/opt/theatreads` | Target deployment directory on the OCI instance |
| `OCI_SSH_PORT` | Optional | `22` | SSH port on the OCI VM |
| `APP_PORT` | Optional | `80` | Public port mapped on the OCI VM (`80` for direct HTTP, or `5080` if using Nginx on `80/443`) |
| `POSTGRES_DB` | Optional | `theatreads` | PostgreSQL database name |
| `POSTGRES_USER` | Optional | `theatreads_app` | PostgreSQL username |
| `POSTGRES_IMAGE` | Optional | `postgres:16-alpine` | Docker image for bundled PostgreSQL |
| `CORS_ORIGIN_0` | Recommended | `http://localhost` | Your site URL, e.g. `http://129.154.xxx.xxx` or `https://ads.yourdomain.com` |
| `CORS_ORIGIN_1` | Optional | `http://127.0.0.1` | Secondary origin (e.g. `https://www.yourdomain.com`) |

---

## 3. Deploy & Verify

1. Push to `main` (or open **Actions → Build & Deploy TheatreAds to OCI → Run workflow**).
2. On first startup, ASP.NET Core automatically applies all PostgreSQL EF Core migrations (`Migrations/Postgres`) and seeds initial data (admin `admin` / `Admin@123`, services, sample theatres, and sample movie posters).
3. Open `http://YOUR_OCI_PUBLIC_IP` and verify, then change the default admin password immediately.

---

## 4. PostgreSQL Backup & Optional HTTPS

### Backup PostgreSQL on OCI
```bash
cd /opt/theatreads
docker compose exec -T postgres pg_dump -U theatreads_app -d theatreads > backup_$(date +%F).sql
```

### Custom Domain + Free HTTPS (Nginx + Certbot)
1. Set GitHub Variable `APP_PORT` = `5080` and `CORS_ORIGIN_0` = `https://your-domain.com`.
2. Copy [`deploy/oci/nginx.conf.example`](../deploy/oci/nginx.conf.example) to `/etc/nginx/sites-available/theatreads`, update `server_name`, enable it, and run:
   ```bash
   sudo apt-get install -y nginx certbot python3-certbot-nginx
   sudo certbot --nginx -d your-domain.com -d www.your-domain.com
   ```
