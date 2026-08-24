# SkillGraph

A graph-powered career exploration application that connects people, skills, jobs, and companies.

## Overview

SkillGraph recommends jobs based on a person's skills and shows the skill gap for a selected job.

The core graph is:

```text
Person → Skill → Job → Company
```

## Why a Graph Database?

The main value of this project is the relationships between entities.

A job recommendation requires traversing multiple relationships:

```text
Person
  ↓ HAS_SKILL
Skill
  ↓ REQUIRED_FOR
Job
  ↓ AT_COMPANY
Company
```

This makes graph traversal a natural fit for the use case compared with managing the same relationships through multiple relational join tables.

## Features

- Skill-based job recommendations
- Matched skill count
- Skill gap analysis
- Matched and missing skills
- Multi-hop Cypher queries
- Parameterized queries
- Responsive UI
- Loading, empty, and error states
- Dockerized frontend and backend

## Tech Stack

- **Frontend:** Angular, TypeScript, HTML, CSS, Nginx
- **Backend:** ASP.NET Core 10, C#
- **Database:** CognoDB Cloud, openCypher, Bolt
- **DevOps:** Docker, Docker Compose
- **Driver:** Official Neo4j Driver

## Architecture

```text
Browser
   │
   ▼
Angular + Nginx
   │
   ▼
ASP.NET Core 10
   │
   ▼
Neo4j Driver
   │
   ▼
CognoDB Cloud
```

## Data Model

### Nodes

| Node      | Description            |
| --------- | ---------------------- |
| `Person`  | Candidate/user         |
| `Skill`   | Technical skill        |
| `Job`     | Career opportunity     |
| `Company` | Company offering a job |

### Relationships

| Relationship   | Description    |
| -------------- | -------------- |
| `HAS_SKILL`    | Person → Skill |
| `REQUIRED_FOR` | Skill → Job    |
| `AT_COMPANY`   | Job → Company  |

```text
(:Person)
    │
    │ HAS_SKILL
    ▼
(:Skill)
    │
    │ REQUIRED_FOR
    ▼
(:Job)
    │
    │ AT_COMPANY
    ▼
(:Company)
```

## Main Graph Query

The application uses a multi-hop traversal to find jobs connected to a person's skills and the companies offering them:

```cypher
MATCH (p:Person)-[:HAS_SKILL]->(s:Skill)
      -[:REQUIRED_FOR]->(j:Job)
      -[:AT_COMPANY]->(c:Company)
RETURN
    p.name AS person,
    j.title AS job,
    c.name AS company,
    count(DISTINCT s) AS matchedSkills
ORDER BY matchedSkills DESC;
```

Application queries use parameters instead of concatenating user input:

```cypher
MATCH (p:Person {name: $personName})
      -[:HAS_SKILL]->(s:Skill)
      -[:REQUIRED_FOR]->(j:Job)
      -[:AT_COMPANY]->(c:Company)
RETURN
    j.title AS jobTitle,
    c.name AS company,
    count(DISTINCT s) AS matchedSkills
ORDER BY matchedSkills DESC;
```

## API

### Health Check

```http
GET /api/health
```

### Recommended Jobs

```http
GET /api/jobs/recommended/{personName}
```

Example:

```http
GET /api/jobs/recommended/Mahmoud
```

### Skill Gap

```http
GET /api/jobs/{jobTitle}/skill-gap/{personName}
```

## Project Structure

```text
SkillGraph/
├── SkillGraph.API/
│   ├── Configuration/
│   ├── Controllers/
│   ├── Infrastructure/
│   ├── Jobs/
│   ├── Middleware/
│   ├── Dockerfile
│   └── Program.cs
│
├── SkillGraph.Client/
│   ├── src/
│   └── Dockerfile
│
├── Database/
│   └── seed.cypher
│
├── docs/
│   └── screenshots/
│
├── docker-compose.yml
├── .env.example
├── .gitignore
└── README.md
```

## Setup

### Requirements

- .NET 10 SDK
- Node.js and npm
- CognoDB Cloud
- Docker Desktop (optional)

### Database Configuration

Create a CognoDB instance and configure:

```text
CognoDB:Uri
CognoDB:Username
CognoDB:Password
```

For Docker:

```env
COGNODB_URI=bolt+s://your-instance.databases.cognodb.com
COGNODB_USERNAME=cognodb
COGNODB_PASSWORD=your-password
```

Do not commit `.env` or database credentials.

### Run with Docker

```bash
docker compose up --build
```

Frontend:

```text
http://localhost
```

Backend:

```text
http://localhost:8080
```

Stop:

```bash
docker compose down
```

## Screenshots

### Dashboard

![Dashboard](docs/screenshots/dashboard.png)

### Recommended Jobs

![Recommendations](docs/screenshots/recommendations.png)

### Graph

![Skill Gap](docs/screenshots/graph.png)

## Demo

**Screen Recording:**  
[Watch the SkillGraph Demo](docs/screenshots/Demo_On_Docker.mp4)

## Author

**Mahmoud Abdo**

Computer Science Student — Mansoura University
