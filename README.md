# RAFIQ — Integrated Educational & Course Management Platform

**Course Name:** Modern Development Tools  
**Course Code:** CS 312  
**Team Number:** 23  

---

## Table of Contents
1. [Problem Definition & Requirements](#a-problem-definition--requirements)
   - [Project Name & Description](#1-project-name--description)
   - [Problem Definition](#2-problem-definition)
   - [Project Objectives](#3-project-objectives)
   - [Target Users & Main Actors](#4-target-users--main-actors)
   - [Main Functional Requirements](#5-main-functional-requirements)
2. [Technical Documentation](#b-technical-documentation)
   - [System Separation & Repository Structure](#1-system-separation--repository-structure)
   - [Architecture & CS 312 Technical Mapping](#2-architecture--cs-312-technical-mapping)
   - [Technologies Used](#3-technologies-used)
   - [Backend API Setup & Execution (`RAFIQ.APIs`)](#4-backend-api-setup--execution-rafiqapis)
   - [Cloud Tunneling & Remote Access via ngrok](#5-cloud-tunneling--remote-access-via-ngrok)
   - [Desktop Solution Setup & Execution (`RAFIQ.Desktop` + `RAFIQ.NetworkServer`)](#6-desktop-solution-setup--execution-rafiqdesktop--rafiqnetworkserver)
   - [Client Connection & IP/Port Configuration](#7-client-connection--ipport-configuration)
   - [Multithreading & Asynchronous Programming Features](#8-multithreading--asynchronous-programming-features)
   - [Network Application Features (REST & TCP Socket Server)](#9-network-application-features-rest--tcp-socket-server)
   - [Production Features Deferred in Current Release (Caching & Paymob)](#10-production-features-deferred-in-current-release-caching--paymob)

---

## A. Problem Definition & Requirements

### 1. Project Name & Description
* **Project Name:** **RAFIQ** (Educational & Course Management Platform)
* **Project Description:** RAFIQ is a decoupled, cloud-enabled educational management ecosystem built across two independent Visual Studio solutions:
  1. **Backend Solution (`RAFIQ.APIs`):** A standalone **ASP.NET Core 8 Web API** built with Clean Architecture, Entity Framework Core, SQL Server, ASP.NET Core Identity, JWT authentication, and **Azure Blob Storage** video streaming—exposed for remote/cloud testing via **ngrok** HTTPS tunneling.
  2. **Desktop Client & TCP Server Solution (`RAFIQ.Desktop`):** A standalone **C# Windows Forms (.NET 8)** application styled with **AntdUI** (`RAFIQ.Desktop`), supported by its own shared contracts library (`RAFIQ.Core`), typed HTTP client service layer (`RAFIQ.Services`), and standalone multi-client **TCP Socket Notification Server** (`RAFIQ.NetworkServer`).

### 2. Problem Definition
Educational academies and training centers offering hybrid (online + classroom) programs face four core operational and technical challenges:
1. **Fragmented Management Workflows:** Online video courses and physical classroom batches are frequently managed in disconnected spreadsheets or separate tools, causing duplicated student records and inconsistent enrollment tracking.
2. **Unsecured Video Distribution:** Hosting educational videos on standard links without short-lived authorization or IP binding exposes proprietary course content to unauthorized sharing and piracy.
3. **Lack of Real-Time Operational Visibility:** Administrators and staff lack immediate desktop notifications and live telemetry for system events, broadcasts, and connected desktop sessions.
4. **Tightly Coupled Legacy Clients:** Monolithic desktop apps that embed direct database access or blocking I/O are insecure, unscalable, and freeze during large multipart video or resume uploads.

### 3. Project Objectives
* **Decouple Frontend & Backend:** Maintain a strict architectural boundary where `RAFIQ.Desktop` communicates exclusively with `RAFIQ.APIs` over RESTful HTTPS (`HttpClient` + JWT) and with `RAFIQ.NetworkServer` over TCP sockets—with zero direct database coupling in the desktop client.
* **Support Cloud & Remote Connectivity:** Integrate **Azure Blob Storage** for cloud video hosting alongside **ngrok** secure HTTPS tunneling so remote desktop clients, mobile browsers, and external evaluators can access the API over the internet without full cloud VM deployment.
* **Unify Hybrid Learning Management:** Centralize online course creation, structured curriculum sections, video lessons, and offline batch schedules inside one relational SQL Server database exposed via REST endpoints.
* **Enforce Role-Based Access Control (RBAC):** Dynamically adapt the desktop workspace, navigation menus, and API endpoints based on JWT role claims (`Admin`, `Instructor`, `Student`).
* **Guarantee Non-Blocking UI Responsiveness:** Implement the **Model-View-Presenter (MVP)** architectural pattern alongside `async/await` I/O, progress-tracked upload streams, and safe cross-thread UI marshaling.
* **Deliver Real-Time Socket Communication & Analytics:** Provide a custom TCP client-server messaging subsystem alongside GDI+ visual operational analytics and CSV exports.

### 4. Target Users & Main Actors
| Actor / Role | Core Responsibilities & System Interactions |
| :--- | :--- |
| **Administrator (`Admin`)** | Reviews and approves/rejects instructor onboarding applications (downloading resumes), creates and manages in-person training batches and weekly schedules, monitors enrollments across all programs, broadcasts TCP announcements, and inspects system-wide analytics. |
| **Instructor (`Instructor`)** | Submits instructor applications with CV/resume attachments, creates online courses with thumbnails, organizes curriculum sections, uploads lesson videos to cloud storage with real-time byte progress bars, and manages assigned courses. |
| **Student (`Student`)** | Registers an account, browses and filters available online courses and in-person batches, enrolls in programs, receives live TCP announcements, and streams protected cloud video lessons via time-limited SAS URLs. |

### 5. Main Functional Requirements
* **Authentication & Registration:** Secure user login (`POST /api/Account/login`) with JWT issuance and student self-registration (`POST /api/Account/register`) backed by client-side and server-side validation (`EmailValidator`, `PasswordValidator`, `PhoneValidator`).
* **Dynamic Role-Based Workspace:** Automatic routing (`RoleRouter` & `RoleNavigationCatalog`) that adapts sidebar navigation and available views per authenticated role.
* **Online Course & Curriculum CRUD:** Create, read, update, and filter online courses (`OnlineCourse`), nested curriculum sections (`Section`), and video lessons (`Lesson`), including thumbnail and video file uploads.
* **Offline Batch & Schedule Management:** Create and manage physical training cohorts (`Batch`) with capacity limits, locations, rounds, status tracking (`Available`, `OnGoing`, `NotAvailable`), and recurring weekly schedules (`BatchSchedule`).
* **Instructor Onboarding Workflow:** Submit applications with work preferences (`Remote`, `Onsite`, `Hybrid`) and securely download private resumes (`PrivateStorage/Resumes`).
* **Enrollment Management:** Enroll students in online courses (`OnlineEnrollment`) and physical batches (`BatchEnrollment`) with duplicate and capacity validation.
* **Protected Cloud Video Streaming:** Upload lesson videos to **Azure Blob Storage** and generate 15-minute, client-IP-restricted Shared Access Signature (SAS) URLs (`GET /api/OnlineCourse/lessons/{lessonId}/video`) for secure playback.
* **Remote Cloud Tunneling (ngrok):** Expose `RAFIQ.APIs` over a public HTTPS **ngrok** URL so separate machines running `RAFIQ.Desktop` or testing Swagger UI can interact with cloud-backed features remotely.
* **Reports, Statistics & Visualization:** Aggregate course and batch metrics into KPI cards, Bar Charts, Donut Charts, Comparison Charts, summary tables, and downloadable CSV exports.
* **Real-Time TCP Notifications & Logs:** Connect desktop clients to `RAFIQ.NetworkServer` for live broadcast messaging, connection state monitoring, and timestamped activity logs.

---

## B. Technical Documentation

### 1. System Separation & Repository Structure
The platform is split into **two completely separate Visual Studio solutions / repositories** that communicate solely over network protocols (HTTPS REST & TCP Sockets):

#### Solution 1: Backend API Solution (`RAFIQ.APIs`)
* **`RAFIQ.APIs` (Web API Entry Point):** REST controllers (`AccountController`, `OnlineCourseController`, `BatchController`, `InstructorApplicationController`), JWT middleware, `UseForwardedHeaders` (for accurate client IP resolution behind ngrok/proxies), global exception handling, and Swagger/OpenAPI documentation.
* **`RAFIQ.Application`:** Application business services, DTO mappings, and validation rules.
* **`RAFIQ.Domain`:** Core domain entities (`OnlineCourse`, `Section`, `Lesson`, `Batch`, `BatchSchedule`, `InstructorApplication`, `OnlineEnrollment`, `BatchEnrollment`) and repository/Unit of Work interfaces.
* **`RAFIQ.Infrastructure`:** EF Core `RafiqContext` (SQL Server), Repository & Unit of Work implementations, ASP.NET Core Identity configuration, and **Azure Blob Storage** SAS generator.

#### Solution 2: Desktop Client & TCP Server Solution (`RAFIQ.Desktop`)
* **`RAFIQ.Desktop` (Windows Forms GUI — `.NET 8.0-windows`):**
  - Built with **MVP (Model-View-Presenter)** architecture (`Forms/`, `Controls/`, `Presenters/`, `Navigation/`, `State/`).
  - Key Screens: `LoginForm`, `RegisterForm`, `MainShellForm`, `CourseListControl`, `CourseCreateForm`, `LessonVideoForm`, `BatchListControl`, `InstructorApplicationsControl`, `ReportsStatisticsControl`, and `TcpNotificationsControl`.
* **`RAFIQ.Core` (Client Shared Contracts & Protocol Library):**
  - Client-side Request/Response DTOs, Enums, Role Constants (`AppRoles`), Input Validators, Service Interfaces, and TCP Framing/Protocol Models (`TcpFraming`, `TcpNetworkModels`).
* **`RAFIQ.Services` (Typed HTTP Client Layer):**
  - Consumes `RAFIQ.APIs` (locally or over an **ngrok** HTTPS cloud tunnel) using `HttpClient` (`AccountService`, `OnlineCourseService`, `BatchService`, `InstructorApplicationService`, `DashboardService`), `AuthDelegatingHandler` (automatic JWT header injection + `ngrok-skip-browser-warning`), and `ProgressStreamContent` (real-time upload progress).
* **`RAFIQ.NetworkServer` (Standalone TCP Socket Server):**
  - Asynchronous `TcpListener` host handling real-time multi-client desktop notifications, broadcast messages, and live activity logs.

---

### 2. Architecture & CS 312 Technical Mapping
All CS 312 course requirements are implemented across the two decoupled solutions:
* **Complete Visual Studio Solution & OOP Organization:** Cleanly separated multi-project client and server solutions applying MVP, Repository, Unit of Work, Specification, and Dependency Injection patterns.
* **Windows Forms GUI, Controls & Event Handling:** Custom `UserControl` workspaces, modal dialogs, sidebar navigation, search/filter inputs, and event-driven presenters (`Control.Load`, `Click`, `TextChanged`, `ProgressChanged`).
* **Advanced GUI & GDI+ / Graphics / Visualization:** Styled with **AntdUI** custom-drawn controls alongside GDI+ visual charts in `ReportsStatisticsControl` (KPI metric cards, Category Bar Chart, Batch Status Donut Chart, Courses vs. Batches Comparison Chart) and structured summary tables with data binding and CSV export.
* **Complete Database-Driven Application & Transactions:** SQL Server persistence (`RafiqContext`) inside the API backend supporting full CRUD, search, specification filtering, validation, and atomic Unit of Work transactions (`CompleteAsync()`), consumed over REST by the WinForms client.
* **Multithreading, Asynchronous Programming & TCP Networking:** Non-blocking `async/await` HTTP and socket pipelines, concurrent multi-client TCP server tasks, `Control.Invoke` UI marshaling, and 4-byte length-prefixed TCP socket framing.

---

### 3. Technologies Used
* **Framework & Language:** C# 12, .NET 8.0 (`net8.0` for API/Core/Services/NetworkServer; `net8.0-windows` for Desktop)
* **Desktop UI & Graphics:** Windows Forms, AntdUI, GDI+ Custom Charting
* **Backend & Networking:** ASP.NET Core 8 Web API, `System.Net.Http.HttpClient`, `System.Net.Sockets` (`TcpListener` / `TcpClient`)
* **Database & ORM:** Microsoft SQL Server, Entity Framework Core 8, ASP.NET Core Identity
* **Cloud Storage, Security & Tunneling:** **Azure Blob Storage** (IP-Restricted User-Delegation SAS URLs), JWT Bearer Authentication, **ngrok** HTTPS Reverse Tunneling
* **Dependency Injection & Configuration:** `Microsoft.Extensions.DependencyInjection`, `Microsoft.Extensions.Configuration.Json` (`appsettings.json`)

---

### 4. Backend API Setup & Execution (`RAFIQ.APIs`)
1. **Prerequisites:** Install **.NET 8 SDK** and **Microsoft SQL Server** (LocalDB, Express, or Developer Edition).
2. **Configure Database & Azure Storage (`RAFIQ.APIs/appsettings.json`):**
   Open `RAFIQ.APIs/appsettings.json` in the **Backend API** solution and verify `DefaultConnection` (and Azure Storage account settings if testing cloud video uploads):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=RafiqDb;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```
3. **Apply Database Migrations / Setup SQL Schema:**
   In the Backend API solution directory, run:
   ```bash
   dotnet ef database update --project RAFIQ.Infrastructure --startup-project RAFIQ.APIs
   ```
   *(Running the API also triggers automatic database migration and seeds default roles `Admin`, `Instructor`, and `Student`.)*
4. **Run the Backend API Server:**
   - **Visual Studio:** Open the Backend API solution, set `RAFIQ.APIs` as Startup Project, and press **F5** / **Ctrl+F5**.
   - **CLI:**
     ```bash
     dotnet run --project RAFIQ.APIs
     ```
   - **Default Local Listening URL:** `https://localhost:7034` (or HTTP `http://localhost:5214`; Swagger UI available at `/swagger`).

---

### 5. Cloud Tunneling & Remote Access via ngrok
To demonstrate and test cloud-connected workflows across separate machines (such as running `RAFIQ.Desktop` on a client laptop while `RAFIQ.APIs` and SQL Server run on a host machine, or inspecting Swagger UI from a mobile device), RAFIQ uses **ngrok** to expose the local API over a public, TLS-encrypted HTTPS endpoint:

1. **Start the ngrok Tunnel (pointing to the Backend API port):**
   With `RAFIQ.APIs` running locally, open a terminal and execute:
   ```bash
   ngrok http https://localhost:7034
   ```
   *(Or `ngrok http 5214` if tunneling the HTTP port.)*
2. **Obtain the Public Cloud Forwarding URL:**
   ngrok generates a public HTTPS endpoint (e.g., `https://<subdomain>.ngrok-free.dev`) that forwards traffic securely to `RAFIQ.APIs`.
3. **Configure `RAFIQ.Desktop` to Use the Cloud Tunnel:**
   Update `ApiSettings:BaseUrl` in `RAFIQ.Desktop/appsettings.json` to the ngrok forwarding URL:
   ```json
   {
     "ApiSettings": {
       "BaseUrl": "https://<subdomain>.ngrok-free.dev/"
     }
   }
   ```
4. **Bypassing the ngrok Interstitial & Forwarding Client IP:**
   - **HTTP Header:** `RAFIQ.Services` includes the `ngrok-skip-browser-warning: true` request header on `HttpClient` calls so free-tier ngrok tunnels return raw JSON directly instead of the HTML browser warning interstitial.
   - **Client IP Resolution (`X-Forwarded-For`):** Because ngrok acts as a reverse proxy, `RAFIQ.APIs` uses ASP.NET Core `ForwardedHeadersMiddleware` (`UseForwardedHeaders`) so Azure Blob Storage SAS tokens bind accurately to the remote client's public IP address.

---

### 6. Desktop Solution Setup & Execution (`RAFIQ.Desktop` + `RAFIQ.NetworkServer`)
Open the separate **Desktop Client** solution (`RAFIQ.Desktop.slnx` / `RAFIQ.Desktop.sln`), which contains `RAFIQ.Desktop`, `RAFIQ.Core`, `RAFIQ.Services`, and `RAFIQ.NetworkServer`:

1. **Restore Packages & Build:**
   ```bash
   dotnet restore
   dotnet build
   ```
2. **Start the TCP Notification Server (`RAFIQ.NetworkServer`):**
   ```bash
   dotnet run --project RAFIQ.NetworkServer
   ```
   - **Default TCP Listener:** `127.0.0.1:9000`
3. **Start the Windows Forms Desktop Client (`RAFIQ.Desktop`):**
   - **Visual Studio:** Configure Multiple Startup Projects (`RAFIQ.NetworkServer` and `RAFIQ.Desktop`) or run `RAFIQ.NetworkServer` first, then set `RAFIQ.Desktop` as Startup Project and press **F5**.
   - **CLI (in a separate terminal):**
     ```bash
     dotnet run --project RAFIQ.Desktop
     ```

---

### 7. Client Connection & IP/Port Configuration

#### 1. Desktop Client -> Backend REST API (`RAFIQ.Desktop/appsettings.json`)
Set `BaseUrl` to either the local API endpoint or your active **ngrok** cloud tunnel URL:
```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7034/"
  }
}
```

#### 2. Desktop Client -> TCP Notification Server (`TcpNotificationsControl`)
1. Log into `RAFIQ.Desktop` (or register a new account via **Create Account**).
2. Open **Live Notifications** from the sidebar.
3. Verify the target socket endpoint in the top bar:
   - **Server IP:** `127.0.0.1`
   - **Port:** `9000`
4. Click **Connect** to establish a persistent TCP session, send live broadcasts, and monitor real-time activity logs.

#### Network Endpoints Summary
| Solution / Component | Protocol | Host / IP Address | Port | Configuration Location |
| :--- | :--- | :--- | :--- | :--- |
| **Backend Solution (`RAFIQ.APIs` — Local)** | HTTPS (REST) | `localhost` (`127.0.0.1`) | `7034` | `RAFIQ.APIs/Properties/launchSettings.json` |
| **Backend Cloud Tunnel (`ngrok`)** | HTTPS (Tunnel) | `*.ngrok-free.dev` | `443` | `RAFIQ.Desktop/appsettings.json` (`ApiSettings:BaseUrl`) |
| **Desktop Solution (`RAFIQ.NetworkServer`)** | TCP (Custom Framing) | `127.0.0.1` | `9000` | `RAFIQ.NetworkServer` & `TcpNotificationsControl` |
| **Database (`SQL Server`)** | TDS (TCP) | `.` / `localhost` | `1433` | `RAFIQ.APIs/appsettings.json` (`ConnectionStrings:DefaultConnection`) |

---

### 8. Multithreading & Asynchronous Programming Features
* **Non-Blocking Asynchronous I/O (`async/await`):** Every REST request in `RAFIQ.Services`, database query in `RAFIQ.APIs`, and socket read/write operation executes asynchronously on `ThreadPool` worker threads so the WinForms UI thread never freezes.
* **Streaming File Uploads with Progress Reporting:** `ProgressStreamContent` wraps `HttpContent` to stream large lesson videos (destined for Azure Blob Storage), course thumbnails, and PDF resumes in chunks over HTTPS while firing `ProgressChanged` events to update UI progress bars smoothly.
* **Concurrent Multi-Client TCP Server:** `RafiqTcpServer` runs an asynchronous `AcceptTcpClientAsync()` loop and spawns an isolated background `Task` (`HandleClientAsync`) per connected desktop client so multiple users can send and receive broadcasts concurrently.
* **Thread Synchronization & Safe UI Marshaling:**
  - `RafiqTcpServer` protects shared client registries and broadcast state using thread-safe locking and graceful `CancellationTokenSource` shutdown tokens.
  - `RAFIQ.Desktop` marshals background socket listener events (`MessageReceived`, `ConnectionStateChanged`, `LogGenerated`) safely back onto the WinForms UI thread via `Control.Invoke` / `BeginInvoke`.

---

### 9. Network Application Features (REST & TCP Socket Server)
* **RESTful HTTP/HTTPS Communication (`RAFIQ.Services` -> `RAFIQ.APIs` / `ngrok`):**
  - Uses `Microsoft.Extensions.Http` typed clients registered via Dependency Injection.
  - `AuthDelegatingHandler` automatically intercepts outgoing API calls, injects the `Authorization: Bearer <token>` header from `AuthManager`, and appends `ngrok-skip-browser-warning` for seamless cloud tunnel communication.
* **Custom TCP Socket Protocol (`TcpFraming` & `TcpNetworkModels`):**
  - Prevents TCP stream fragmentation and packet coalescing by prepending a **4-byte big-endian length prefix** to every UTF-8 JSON payload.
  - Supports structured message types (system announcements, user chat/broadcasts, connection handshakes, and live telemetry logs) with automatic disconnect detection and reconnection support.

---

### 10. Production Features Deferred in Current Release (Caching & Paymob)
To keep this academic release (`v1.0` — CS 312 Submission) self-contained, deterministic, and straightforward to evaluate locally or over ngrok without external payment sandbox credentials or extra cache servers, the following two production modules were designed in our architecture but **intentionally excluded from this version**:
* **Distributed / In-Memory Response Caching:** Caching layers (such as Redis / `IMemoryCache` for public course catalog endpoints) are omitted in this build so evaluators can immediately observe real-time database CRUD changes, enrollment count updates, and chart refreshes without cache-invalidation delays.
* **Paymob Payment Gateway Integration:** Online payment checkout flows via **Paymob** (payment keys, iframe callbacks, and HMAC webhook verification for paid course enrollments) are disabled in this version; student enrollments execute directly through the transactional enrollment endpoints so all course and batch workflows can be tested end-to-end.
