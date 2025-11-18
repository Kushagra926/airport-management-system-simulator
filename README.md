Airport Management System Simulator
A full-scale backend simulation of airport technical operations

Project Overview

This project simulates the complete airport operations ecosystem, including:

✔ Flight operations
✔ Baggage handling
✔ Air traffic support (ATS)
✔ Maintenance & engineering (MRO)
✔ Passenger management
✔ Resource allocation
✔ Real-time dashboards
✔ Event-driven communication (Kafka)

This is designed using industry-grade architecture used by real airports & aviation software companies.

Architecture (High-Level)
                           ┌───────────────────────────┐
                           │       API Gateway          │
                           └──────────────┬────────────┘
                                          │
       ┌──────────────────────────────────┼──────────────────────────────────┐
       │                                  │                                  │
┌───────────────┐                ┌────────────────┐                ┌─────────────────┐
│ Flight Service │                │ Baggage Service│                │ Passenger Svc   │
└──────┬────────┘                └──────┬─────────┘                └──────┬──────────┘
       │                                 │                                │
       └───► Kafka (Producers/Consumers) ◄────────────────────────────────┘
                     │
                     ▼
           ┌──────────────────────┐
           │  Schema Registry     │
           └──────────────────────┘

All services use:
- PostgreSQL  
- Redis  
- Kafka  
- Keycloak Authentication  

Tech Stack
Backend

Node.js (JavaScript)

Express.js

PostgreSQL (Prisma ORM)

Redis

Kafka (Confluent)

Schema Registry

Keycloak (Authentication)

Infrastructure

Docker + Docker Compose

Multi-container architecture

Frontend (Later Phase)

React

WebSocket dashboards

Project Structure
airport-management-system-simulator/
│
├── infra/                     → All Docker containers (Kafka, Redis, PG, Keycloak)
│
├── services/
│   ├── flight-service/        → First microservice
│   ├── baggage-service/
│   ├── ats-service/
│   ├── mro-service/
│   └── passenger-service/
│
├── api-gateway/               → Gateway for routing requests
│
├── ui-dashboard/              → React dashboard (future)
│
└── shared-libs/               → Reusable utilities, DTOs, Kafka wrappers

