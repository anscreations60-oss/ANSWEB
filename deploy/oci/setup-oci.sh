#!/usr/bin/env bash
set -euo pipefail

# One-time bootstrap script for an OCI Compute VM (Ubuntu 22.04/24.04 or Oracle Linux 8/9)
# Usage: curl or copy to the OCI VM and run: sudo bash setup-oci.sh [app_dir] [app_port]

APP_DIR="${1:-/opt/theatreads}"
APP_PORT="${2:-80}"

echo "=== 1. Creating application & persistent data directories at $APP_DIR ==="
mkdir -p "$APP_DIR/app" "$APP_DIR/data/App_Data" "$APP_DIR/data/uploads"
chown -R "${SUDO_USER:-$USER}:${SUDO_USER:-$USER}" "$APP_DIR"

echo "=== 2. Installing Docker & Docker Compose plugin if missing ==="
if ! command -v docker >/dev/null 2>&1; then
  if [ -f /etc/debian_version ]; then
    apt-get update
    apt-get install -y ca-certificates curl gnupg rsync
    install -m 0755 -d /etc/apt/keyrings
    curl -fsSL https://download.docker.com/linux/ubuntu/gpg | gpg --dearmor -o /etc/apt/keyrings/docker.gpg
    chmod a+r /etc/apt/keyrings/docker.gpg
    . /etc/os-release
    echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.gpg] https://download.docker.com/linux/${ID} ${VERSION_CODENAME} stable" \
      > /etc/apt/sources.list.d/docker.list
    apt-get update
    apt-get install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
  elif [ -f /etc/oracle-release ] || [ -f /etc/redhat-release ]; then
    dnf install -y dnf-utils rsync curl
    dnf config-manager --add-repo https://download.docker.com/linux/centos/docker-ce.repo
    dnf install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
  else
    curl -fsSL https://get.docker.com | sh
  fi
  systemctl enable --now docker
fi

if [ -n "${SUDO_USER:-}" ]; then
  usermod -aG docker "$SUDO_USER" || true
fi

echo "=== 3. Opening OS firewall port $APP_PORT (plus 80/443) ==="
if command -v firewall-cmd >/dev/null 2>&1 && systemctl is-active --quiet firewalld; then
  firewall-cmd --permanent --add-port="${APP_PORT}/tcp"
  firewall-cmd --permanent --add-service=http
  firewall-cmd --permanent --add-service=https
  firewall-cmd --reload
elif command -v iptables >/dev/null 2>&1; then
  # OCI Ubuntu images use iptables with an explicit REJECT rule; insert ACCEPT before REJECT
  for p in "$APP_PORT" 80 443; do
    if ! iptables -C INPUT -p tcp --dport "$p" -m state --state NEW -j ACCEPT 2>/dev/null; then
      iptables -I INPUT 6 -m state --state NEW -p tcp --dport "$p" -j ACCEPT || iptables -I INPUT 1 -p tcp --dport "$p" -j ACCEPT
    fi
  done
  if command -v netfilter-persistent >/dev/null 2>&1; then
    netfilter-persistent save || true
  fi
fi

echo "=== Bootstrap complete! ==="
echo "Remember to also open TCP ingress ports $APP_PORT (and 80/443) in your OCI VCN Security List."
