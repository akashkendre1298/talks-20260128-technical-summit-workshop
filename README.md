# GitHub Copilot Workshop – .NET / Visual Studio (Refactoring Example)

⚠️ **Important:** This repository contains **intentionally suboptimal code**.  
The purpose of this project is **not** to showcase best practices upfront, but to **demonstrate live how GitHub Copilot can help improve real-world code** in Visual Studio.

---

## Context

This repository contains example code used in a **live workshop** as part of the following conference talk:

> **Effiziente Entwicklung mit GitHub Copilot in Visual Studio: KI als Pair Programmer & Best Practices**  
> 
>
> This is example code for the workshop conducted during the talk by  
> **Dr. Matthias Liebeck** at **technical SUMMIT 2026**,  
> **28 January 2026**, Microsoft Office Munich.

The goal of the workshop is to demonstrate, step by step, how **GitHub Copilot** can support developers when:

- understanding existing code
- refactoring legacy-style code
- improving validation and consistency
- adding test coverage
- working with agentic coding using instruction files and agents

Participants are encouraged to **clone this repository and actively follow along** during the session.

---

## What This Repository Is (and Is Not)

### ✅ What this is
- A deliberately **messy ASP.NET Core Web API**
- A realistic **brownfield refactoring scenario**
- A hands-on playground for **GitHub Copilot in Visual Studio**
- A basis for discussing **best practices, responsibility, and code reviews**

### ❌ What this is not
- A reference architecture
- Production-ready code
- An example of “how you should build APIs from scratch”

---

## Workshop Scenario

The API simulates a very small **order management system** with several intentional problems:

- Fat controllers with mixed responsibilities
- Inconsistent DTO vs. domain model usage
- String-based status handling
- Fragile and duplicated validation logic
- Minimal test coverage

These issues are **intentional** and serve as starting points for the workshop exercises.

---

## Requirements

To actively follow along during the workshop, you need:

- **Visual Studio 2022 or newer** (GitHub Copilot enabled)
- **.NET SDK 9**
- A **GitHub account**
- An **active GitHub Copilot subscription**
- Basic knowledge of:
  - C#
  - ASP.NET Core Web APIs
  - REST fundamentals

---

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/Liebeck/talks-20260128-technical-summit-workshop
   ```

2. Open the solution:
   ```
   CopilotWorkshop.sln
   ```

3. Set `Workshop.Api` as the startup project.

4. Run the application and open Swagger:
   ```
   https://localhost:<port>/swagger
   ```

---

## Workshop Flow

The workshop is split into three main phases:

1. **Understanding the existing code (Ask Mode)**
2. **Refactoring with GitHub Copilot (Agent Mode)**
3. **Improving test coverage**

You are encouraged to **use the prompts below exactly as written first**,  
and then experiment with variations to observe how Copilot’s behavior changes.

---

## Ask Mode Prompts (Read-Only)

Use **Ask Mode** to analyze and understand the current code before making changes.

### Prompt 1 – High-level understanding
```text
Please summarize what OrdersController does today. List endpoints, responsibilities, and major code smells. Keep it concise.
```

### Prompt 2 – Risk analysis
```text
What are the top 5 risks/bugs in Create and UpdateStatus? Focus on validation, inconsistent behavior, and API contract issues.
```

### Prompt 3 – Refactoring plan
```text
Propose an incremental refactoring plan (max 5 steps) that keeps the existing routes and response JSON stable.
```

---

## Agent Mode Prompts (Code Changes Allowed)

Switch to **Agent Mode** for the actual refactoring steps.

### Prompt 1 – Introduce a service layer
```text
Refactor the API to move business logic out of OrdersController into an OrderService.

Constraints:
- Keep existing routes and query parameters.
- Do not add third-party packages.
- Do not change the seeded data behavior.
- Controllers should return DTOs consistently (no domain models in responses).

Deliverables:
- IOrderService + OrderService
- Small mapping helpers as needed
- Update controllers to be thin
- After each step ensure the solution builds.
```

### Prompt 2 – Normalize status handling
```text
Improve status handling:
- Create a single place to parse/validate status and newStatus values.
- Accept common variants (case-insensitive), but return a clear 400 error for unknown values.
- Remove duplicated if/else chains (replace with a robust approach).
- Do not change routes.
```

### Prompt 3 – Clean up validation
```text
Clean up validation in Create:
- Validate email (basic) and items (no nulls, qty > 0, price >= 0).
- Ensure currency defaults to EUR but is normalized to upper-case 3-letter code.
- Avoid duplicated computations; make the code readable and testable.
```

---

## Test Coverage (Optional)

Improve confidence by extending integration tests.

### Test Prompt
```text
Extend integration tests:
- Add a test that POST /api/orders creates an order and returns 201.
- Then GET that order by id and assert the response contains the same email and currency.
Keep tests resilient (don't assert exact timestamps).
```

---

## Notes on GitHub Copilot Usage

- GitHub Copilot is used here as a **pair programmer**, not an autopilot.
- All generated code must be **reviewed critically**.
- The workshop explicitly highlights:
  - where Copilot excels
  - where it makes incorrect assumptions
  - why developer responsibility remains essential

---

## License

This repository is intended for **educational and workshop purposes**.

You are free to fork and adapt it for your own learning or internal workshops.
