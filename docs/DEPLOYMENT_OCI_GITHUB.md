# Deploying TheatreAds to an OCI Compute Instance via GitHub Actions

This guide explains how to deploy the **Theatre Advertising Booking & Enquiry Portal** automatically from GitHub (`main` branch) to an **Oracle Cloud Infrastructure (OCI) Compute VM** using [`.github/workflows/build-deploy.yml`](../.github/workflows/build-deploy.yml).

The workflow builds both the React frontend and ASP.NET Core 8 Web API on GitHub (`ubuntu-latest`) so your OCI VM does not need Node.js, the .NET SDK, or heavy build RAM, then deploys over SSH with Docker Compose + SQL Server while keeping uploaded images (`wwwroot/uploads/`) and database data (`mssql_data`, `App_Data`) persistent across deployments.

---

## 1. Prepare Your OCI Compute Instance (One-Time Setup)

1. **Create / use an OCI Compute VM** (Ubuntu 22.04/24.04 or Oracle Linux 8/9).
   - **Recommended shape:** AMD / Intel (`x86_64`) for native `mcr.microsoft.com/mssql/server:2022-latest` support, with at least **2 GB+ RAM** (SQL Server Express requires ~2 GB RAM; on smaller VMs add a 2–4 GB swap file or point `DB_CONNECTION_STRING` to an external SQL Server).
   - **ARM64 (`VM.Standard.A1.Flex`):** Set GitHub Variable `MSSQL_IMAGE` to `mcr.microsoft.com/azure-sql-edge:latest`.
2. **Open OCI VCN Security List Ports:**
   - Go to **OCI Console → Networking → Virtual Cloud Networks → Your VCN → Security Lists → Default Security List → Add Ingress Rules**:
     - Source CIDR: `0.0.0.0/0`, IP Protocol: `TCP`, Destination Port Range: `80` (and `443` if configuring HTTPS via Nginx).
     - Ensure SSH (`22`) is open for GitHub Actions (or your IP / GitHub Actions runner ranges).
3. **Run the bootstrap script on your OCI VM:**
   ```bash
   # SSH into your OCI instance (replace user/IP and key path)
   ssh -i /path/to/oci-private-key ubuntu@YOUR_OCI_PUBLIC_IP

   # Download or copy deploy/oci/setup-oci.sh and run:
   sudo bash setup-oci.sh /opt/theatreads 80
   ```
   This installs Docker + Docker Compose plugin, opens the OS firewall (`iptables` / `firewalld`), and creates `/opt/theatreads`.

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
| `SQL_SA_PASSWORD` | Yes | `StrongPass#2026!` | SQL Server `sa` password (must satisfy SQL complexity: min 8 chars, upper, lower, digit, symbol; avoid `$` or quotes) |
| `DB_CONNECTION_STRING` | Optional | `Server=sqlserver,1433;Database=TheatreAdsDb;...` | Leave empty to auto-use the built-in Docker SQL Server container with `SQL_SA_PASSWORD`. Set only if using an external SQL Server |

### B. Repository Variables (`Variables` tab → `New repository variable`)

| Variable Name | Required | Default | Example / Notes |
|---|---|---|---|
| `OCI_DEPLOY_ENABLED` | **Yes** | `false` | Set to `true` to enable automatic deployment to OCI |
| `OCI_APP_DIR` | Optional | `/opt/theatreads` | Target deployment directory on the OCI instance |
| `OCI_SSH_PORT` | Optional | `22` | SSH port on the OCI VM |
| `APP_PORT` | Optional | `80` | Public port mapped on the OCI VM (`80` for direct HTTP, or `5080` if using Nginx on `80/443`) |
| `CORS_ORIGIN_0` | Recommended | `http://localhost` | Your site URL, e.g. `http://129.154.xxx.xxx` or `https://ads.yourdomain.com` |
| `CORS_ORIGIN_1` | Optional | `http://127.0.0.1` | Secondary origin (e.g. `https://www.yourdomain.com`) |
| `MSSQL_IMAGE` | Optional | `mcr.microsoft.com/mssql/server:2022-latest` | On ARM64 Ampere A1 VMs, set to `mcr.microsoft.com/azure-sql-edge:latest` |

---

## 3. Deploy & Verify

1. Push to `main` (or open **Actions → Build & Deploy TheatreAds to OCI → Run workflow**).
2. GitHub Actions will build the app, sync files over SSH (keeping existing `App_Data` and `wwwroot/uploads` intact), start SQL Server + TheatreAds containers, and poll `http://127.0.0.1:<APP_PORT>/api/health`.
3. Open `http://YOUR_OCI_PUBLIC_IP` (or your domain) in a browser and log in as Admin (`admin` / `Admin@123`) — **change the default admin password right away** under **Staff & Users / Site settings**.

---

## 4. Optional: Custom Domain + Free HTTPS (Nginx + Certbot)

1. Set GitHub Variable `APP_PORT` = `5080` and `CORS_ORIGIN_0` = `https://your-domain.com`.
2. Copy [`deploy/oci/nginx.conf.example`](../deploy/oci/nginx.conf.example) to `/etc/nginx/sites-available/theatreads`, update `server_name`, enable it, and run:
   ```bash
   sudo apt-get install -y nginx certbot python3-certbot-nginx
   sudo certbot --nginx -d your-domain.com -d www.your-domain.com
   ```
