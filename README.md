# OPTC Crews V2 - Backend (wip)

This project is a Work In Progress (WIP). It is a completely renewed version of the **optc-crews** backend, built from scratch.

## Tech Stack
- **Framework:** .ΝΕΤ 9.0 (ASP .NET Core)
- **ORM:** Entity Framework Core
- **Database:** PostgreSQL

## Database Approach
The project follows a **Code-First** approach:
- **Fluent API:** Used for entity configurations and relationship mapping.
- **JSONB Support:** Leveraging PostgreSQL's `jsonb` column type to store complex, nested data structures like character abilities and evolutions, ensuring flexibility without sacrificing performance.

## API Endpoints (Current)

### 1. Character Summary List
`GET api/characters`
Returns an array of all characters containing all essential properties needed for searching and filtering within the character catalog.

### 2. Character Detailed Properties
` GET api/characters/{id}`
Returns extended metadata and specific character details (such as full abilities and shop information). This endpoint is designed to fetch detailed information when a user opens a character's modal or profile, keeping the initial list load lightweight.

### 3. Shop Items
Returns a structured object containing all available shop items (units and skulls) grouped by their respective in-game shops.

---
*Note: This project is under active development.*