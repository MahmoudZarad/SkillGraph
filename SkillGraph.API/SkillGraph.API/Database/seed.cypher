// SkillGraph seed data
// CognoDB accepts one Cypher statement per request.
// Run each statement separately in CognoDB if the console does not accept multiple statements.

// 1. Create the person and skills
UNWIND [
  "C#",
  "SQL",
  "Git",
  "REST APIs",
  "Docker",
  "ASP.NET Core",
  "Entity Framework",
  "JavaScript",
  "TypeScript",
  "Angular",
  "Azure",
  "Kubernetes"
] AS skillName
MERGE (s:Skill {name: skillName})
WITH collect(s) AS skills
MERGE (p:Person {name: "Mahmoud"})
WITH p
UNWIND [
  "C#",
  "SQL",
  "Git",
  "REST APIs",
  "Docker",
  "ASP.NET Core",
  "Entity Framework"
] AS skillName
MATCH (s:Skill {name: skillName})
MERGE (p)-[:HAS_SKILL]->(s)
RETURN p.name AS person, count(*) AS skillsLinked;


// 2. Create jobs, companies, and required skills
UNWIND [
  {
    title: ".NET Backend Developer",
    company: "TechCorp",
    skills: ["C#", "SQL", "Git", "REST APIs", "Docker", "ASP.NET Core", "Entity Framework", "Azure"]
  },
  {
    title: "Full Stack Developer",
    company: "TechCorp",
    skills: ["C#", "SQL", "Git", "REST APIs", "JavaScript", "TypeScript", "Angular"]
  },
  {
    title: "DevOps Engineer",
    company: "CloudWorks",
    skills: ["Git", "Docker", "Azure", "Kubernetes"]
  },
  {
    title: "Software Engineer",
    company: "SoftLabs",
    skills: ["C#", "SQL", "Git", "REST APIs", "Docker"]
  },
  {
    title: "ASP.NET Developer",
    company: "NexaTech",
    skills: ["C#", "SQL", "ASP.NET Core", "Entity Framework", "REST APIs"]
  },
  {
    title: "Cloud Engineer",
    company: "CloudWorks",
    skills: ["Docker", "Azure", "Kubernetes", "Git"]
  }
] AS jobData
MERGE (j:Job {title: jobData.title})
MERGE (c:Company {name: jobData.company})
MERGE (j)-[:AT_COMPANY]->(c)
WITH j, jobData
UNWIND jobData.skills AS skillName
MERGE (s:Skill {name: skillName})
MERGE (s)-[:REQUIRED_FOR]->(j)
RETURN count(DISTINCT j) AS jobsCreated;


// 3. Verify the graph
MATCH (p:Person)-[:HAS_SKILL]->(s:Skill)
      -[:REQUIRED_FOR]->(j:Job)
      -[:AT_COMPANY]->(c:Company)
RETURN
  p.name AS person,
  s.name AS skill,
  j.title AS job,
  c.name AS company
ORDER BY j.title, s.name;
