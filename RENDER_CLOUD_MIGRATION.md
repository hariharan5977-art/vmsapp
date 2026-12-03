# Render Cloud Migration & Deployment Guide
## COLOR ON PC Video Management System (VMS) — WAN Gateway

**Document Version:** 1.0  
**Target Platform:** Render Cloud (render.com)  
**Target Service:** `vms-wan-gateway` (Web Service / Docker)  
**Status:** AWS Connections Disabled & Migrated to Render  

---

### 1. Migration Overview

The cloud backend and remote gateway connections previously utilizing AWS Application Load Balancers (`vms-alb-106034903.ap-south-1.elb.amazonaws.com`) and AWS ECS internal DNS (`tvt-bridge.vms.internal`) have been **completely disabled and decoupled from AWS infrastructure**.

The system is now configured to deploy and run on **Render Cloud (render.com)**.

#### Architecture on Render:
```
+-------------------------------------------------------------+
|                 COLOR ON PC VMS (Desktop Client)             |
|                                                             |
|  - Local Mode:   http://localhost:5001/api/                 |
|  - Remote Mode:  https://<your-app>.onrender.com/wan/       |
|  - SignalR Hub:  wss://<your-app>.onrender.com/hubs/events  |
+------------------------------|------------------------------+
                               | (Secure HTTPS / WSS)
                               v
+-------------------------------------------------------------+
|               RENDER CLOUD WEB SERVICE                      |
|                 (vms-wan-gateway)                           |
|                                                             |
|  - ASP.NET Core 8.0 Linux Container                        |
|  - Dynamic $PORT Binding (auto-injected by Render)          |
|  - JWT Authentication & RBAC Policy                         |
|  - WebSocket Frame Relay & Event Distribution               |
|  - Auto-deploy from GitHub repository on push to 'main'     |
+-------------------------------------------------------------+
```

---

### 2. Automated Blueprint Deployment via `render.yaml`

The repository now contains a root [`render.yaml`](./render.yaml) specification file.

#### Steps to Deploy on Render:
1. Log in to your [Render Dashboard](https://dashboard.render.com/).
2. Click **New +** and select **Blueprint**.
3. Connect your GitHub repository (`hariirah070-lab/coloron-vms`).
4. Render will automatically detect [`render.yaml`](./render.yaml) and configure the service:
   - **Service Name:** `vms-wan-gateway`
   - **Environment:** Docker
   - **Dockerfile Path:** `./backend/VmsWanGateway/Dockerfile`
   - **Region:** Singapore (`singapore`)
   - **Health Check Path:** `/wan/health`
5. Click **Apply**. Render will automatically build the Docker image and deploy the live web service.

---

### 3. Manual Web Service Creation (Alternative)

If creating the web service manually on Render without Blueprints:
1. Click **New +** -> **Web Service**.
2. Select your repository: `hariirah070-lab/coloron-vms`.
3. Configure the settings:
   - **Name:** `vms-wan-gateway`
   - **Language:** `Docker`
   - **Dockerfile Path:** `./backend/VmsWanGateway/Dockerfile`
   - **Docker Context:** `.`
   - **Branch:** `main`
4. In **Environment Variables**, add:
   - `ASPNETCORE_ENVIRONMENT`: `Production`
   - `Jwt__Secret`: *(Generate a secure random string of >= 32 characters)*
   - `TvtBridge__BaseUrl`: `http://localhost:5001` (or your edge bridge URL)
   - `Coturn__StunUrl`: `stun:stun.l.google.com:19302`
5. Click **Create Web Service**.

---

### 4. Verification & Testing

Once deployed, test your Render service URL:
- **Health Check:** `https://<your-service>.onrender.com/wan/health`  
  *Expected response:* `{"status":"ok","service":"VmsWanGateway","timestamp":"..."}`
- **Update Endpoint:** `https://<your-service>.onrender.com/wan/system/update-check`

In the COLOR ON Desktop client, you can enter `<your-service>.onrender.com` in the login Server field to connect remotely.
