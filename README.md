# Distributed Event Application

## Overview
This project is a distributed microservices application built with .NET Web API.

## Services
- EventService: manages events
- TicketService: creates tickets and communicates with other services
- NotificationService: stores notifications when tickets are created

## Architecture
Client -> TicketService -> EventService -> NotificationService

## Technologies
- .NET Web API
- EF Core
- SQLite
- Swagger
- Docker / Docker Compose
- GitHub Actions
- Azure App Service

## How to Run Locally
1. dotnet run each service
2. run DemoClient

## How to Run with Docker
docker-compose up --build

## Example Workflow
1. Create event
2. Create ticket
3. TicketService validates event through EventService
4. TicketService sends notification to NotificationService

## Live API
https://eventservice-epbrhwd4f7fyb2eu.canadacentral-01.azurewebsites.net/swagger
