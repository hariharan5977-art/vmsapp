# AWS ECS Fargate Hybrid Deployment Guide

This guide walks you through deploying the containerized VMS backend (`TvtBridge` and `VmsWanGateway`) to serverless **AWS ECS Fargate** using a high-performance **Hybrid Linux/Windows container model**.

---

## Architecture Overview

Instead of running both services on full Windows VMs, we run them as serverless containers on ECS Fargate:
- **`vms-wan-gateway` (Linux Fargate)**: Public-facing gateway handling authentication, SignalR websocket connections, and live stream relays. Runs on ultra-fast, lightweight Linux containers (`aspnet:8.0`).
- **`tvt-bridge` (Windows Fargate)**: Backend service wrapping native C++ NetSDK DLLs and drawing handles. Runs on Windows Server 2022 Core.

```
                  ┌───────────────────────────────┐
                  │      VMS Desktop Client       │
                  └───────────────┬───────────────┘
                                  │ HTTPS / WSS
                                  ▼
                  ┌───────────────────────────────┐
                  │ AWS Application Load Balancer │
                  └───────────────┬───────────────┘
                                  │ HTTP :5002
                                  ▼
                  ┌───────────────────────────────┐
                  │    vms-wan-gateway            │
                  │   (Linux ECS Fargate)         │
                  └───────────────┬───────────────┘
                                  │ HTTP :5001 (Private DNS)
                                  ▼
                  ┌───────────────────────────────┐
                  │          tvt-bridge           │
                  │  (Windows ECS Fargate Core)   │
                  └───────────────────────────────┘
```

---

## Prerequisites
1. **AWS CLI** configured (`aws configure`).
2. **Docker Desktop** configured:
   - For `vms-wan-gateway`: Standard Linux Container mode.
   - For `tvt-bridge`: Windows Containers mode (right-click Docker tray icon -> *Switch to Windows containers...*).
3. An **ECS Cluster** created in a VPC with at least two subnets (public/private).

---

## Step 1: Create AWS ECR Repositories

Create two ECR repositories to store the docker images:
```bash
aws ecr create-repository --repository-name tvt-bridge
aws ecr create-repository --repository-name vms-wan-gateway
```
Note the repository URLs:
- `tvt-bridge`: `<account-id>.dkr.ecr.<region>.amazonaws.com/tvt-bridge`
- `vms-wan-gateway`: `<account-id>.dkr.ecr.<region>.amazonaws.com/vms-wan-gateway`

---

## Step 2: Build and Push Docker Images

### 1. Authenticate Docker to AWS ECR
```bash
aws ecr get-login-password --region <region> | docker login --username AWS --password-stdin <account-id>.dkr.ecr.<region>.amazonaws.com
```

### 2. Build and Push `VmsWanGateway` (Linux)
*Note: Make sure Docker Desktop is in **Linux Containers** mode before running:*
```bash
docker build -t vms-wan-gateway -f VmsWanGateway/Dockerfile .
docker tag vms-wan-gateway:latest <account-id>.dkr.ecr.<region>.amazonaws.com/vms-wan-gateway:latest
docker push <account-id>.dkr.ecr.<region>.amazonaws.com/vms-wan-gateway:latest
```

### 3. Build and Push `TvtBridge` (Windows)
*Note: Switch Docker Desktop to **Windows Containers** mode before running:*
```bash
docker build -t tvt-bridge -f TvtBridge/Dockerfile .
docker tag tvt-bridge:latest <account-id>.dkr.ecr.<region>.amazonaws.com/tvt-bridge:latest
docker push <account-id>.dkr.ecr.<region>.amazonaws.com/tvt-bridge:latest
```

---

## Step 3: Configure ECS Task Definitions

### 1. Gateway Task Definition (`vms-wan-gateway`)
- **Launch Type**: Fargate
- **Operating System Family**: `Linux/X86_64`
- **Task CPU**: `1 vCPU`
- **Task Memory**: `2 GB`
- **Container Definition**:
  - Image: `<account-id>.dkr.ecr.<region>.amazonaws.com/vms-wan-gateway:latest`
  - Port Mappings: `5002` (TCP)
  - **Environment Variables**:
    - `ASPNETCORE_ENVIRONMENT`: `Production`
    - `TvtBridge__BaseUrl`: `http://tvt-bridge.local:5001` *(or your private Service Discovery DNS)*
    - `Jwt__Secret`: `[Your_Secure_Super_Secret_JWT_Key]`
    - `Jwt__Issuer`: `VmsWanGateway`
    - `Jwt__Audience`: `VmsDesktop`

### 2. Bridge Task Definition (`tvt-bridge`)
- **Launch Type**: Fargate
- **Operating System Family**: `Windows Server 2022 Core`
- **Task CPU**: `2 vCPU` (transcoding frames requires multi-core processing)
- **Task Memory**: `4 GB`
- **Container Definition**:
  - Image: `<account-id>.dkr.ecr.<region>.amazonaws.com/tvt-bridge:latest`
  - Port Mappings: `5001` (TCP)

---

## Step 4: Network and Load Balancing Configuration

1. **Application Load Balancer (ALB)**:
   - Create a public-facing ALB.
   - Add an **HTTPS (443)** listener with your SSL certificate.
   - Point the listener to a **Target Group** targeting the `vms-wan-gateway` ECS Service on port `5002` (TCP).
   
2. **Security Groups**:
   - **ALB Security Group**: Allow inbound HTTPS (`443`) from `0.0.0.0/0`.
   - **Gateway Security Group**: Allow inbound TCP (`5002`) only from the ALB Security Group.
   - **Bridge Security Group**: Allow inbound TCP (`5001`) only from the Gateway Security Group.

3. **Private Service Discovery (Cloud Map)**:
   - Create a private namespace under AWS Cloud Map (e.g. `vms.local`).
   - Register the `tvt-bridge` service with the name `tvt-bridge` inside that namespace.
   - Update the Gateway's `TvtBridge__BaseUrl` environment variable to `http://tvt-bridge.vms.local:5001`.

---

## Verification & Health Check

1. **Gateway Status**: Navigate to `https://<your-alb-dns>/wan/health` in your browser. It should return:
   ```json
   {
     "status": "ok",
     "service": "VmsWanGateway"
   }
   ```
2. **Desktop Client Connection**:
   - Open your desktop client.
   - Update the API server endpoint to `https://<your-alb-dns>`.
   - Log in and verify lag-free live streaming and device switching.

---

## Troubleshooting

- **Windows Cold Starts**: Windows base container images are large (~3-5 GB). Startup of a fresh task can take 3-8 minutes on Fargate. Do not alarm if the status remains `PROVISIONING` or `ACTIVATING` for a few minutes.
- **WebSocket Handshake Failure**: Ensure your ALB has **Sticky Sessions** enabled or uses a single-task setup if scaling to prevent SignalR reconnection handshakes landing on different task instances.
- **Log Streaming**: Monitor container logs in real time through **AWS CloudWatch Logs** under the log groups specified in the ECS Task definitions.
