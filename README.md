# MonitorWatcher

> A system monitoring and alerting tool with PagerDuty integration

## ✨ Features
- User authentication with JWT tokens
- Complete CRUD operations for resources
- RESTful API with proper HTTP status codes
- Database migrations and schema management
- Docker containerization with docker-compose
- Professional error handling and validation
- API documentation and testing

## 🧰 Tech Stack
C#, .NET, SQL Server, RabbitMQ

## 🏗️ Architecture
Modern C# .NET Core backend with HTML/CSS/JavaScript frontend, RESTful API, and database persistence

## 🚀 Quick Start

### Prerequisites
- Docker & Docker Compose
- SQLite / PostgreSQL

### Setup

```bash
# Clone the repository
git clone https://github.com/elitsuri/monitorwatcher
cd monitorwatcher

# Copy environment variables
cp .env.example .env
```

### Run

```bash
docker compose up --build
```
