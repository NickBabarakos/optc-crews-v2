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

### 2. Shop Items
`GET api/shops`
Returns a structured object containing all available shop items (units and skulls) grouped by their respective in-game shops.

### 3. Banners
`GET api/banners`
Returns all tavern banners containing complete structural details: 
- **Metadata:** Banner type, title, banner image, duration (`StartDate`, `EndDate`) and exclusive drop chances.
- **New Units:** Quick IDs and counts for newly debuted Legends & Rare Recruits.
- **Character Pools:** Recruitable character IDs per category and rate-boosted units.
- **Step Breakdown:** Multi-pull mechanics (discounts, guaranteed posters, red poster rates and pool sizes)
- **Step Gifts:** Additional reward items tied to specific pull steps. 

---
*Note: This project is under active development.*