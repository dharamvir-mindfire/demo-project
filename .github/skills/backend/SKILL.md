---
name: clean-architecture-aspnetcore
description: "Use when reviewing, refactoring, or creating ASP.NET Core solutions that should follow Clean Architecture. Covers layer boundaries, dependency direction, service placement, DTO/entity ownership, startup composition, dead code cleanup, and build validation for layered .NET apps."
---

# Clean Architecture for ASP.NET Core

## Purpose

Use this skill to review, refactor, and validate ASP.NET Core solutions so they follow Clean Architecture principles:

- separation of concerns
- low coupling
- high cohesion
- testability
- maintainability
- dependency flow inward toward the Domain

---

## Decision flow

### Use this skill when

- a project mixes domain logic, infrastructure code, and API concerns in the same layer
- controllers contain business logic or infrastructure logic
- the Domain project references EF Core, ASP.NET Core, Identity, or database packages
- startup wiring is spread across multiple projects instead of the app composition root
- services, DTOs, models, or helper classes are duplicated across projects
- a build shows naming or namespace drift after a refactor
- you need a review checklist before submitting a refactor

### Do not use this skill when

- the solution is not .NET or ASP.NET Core based
- the task is simply a single-file bug fix unrelated to architecture
- the goal is to generate app scaffolding instead of layering review

---

## Architecture model

```text
Presentation / API
      ↓
Application / Use Cases
      ↓
Domain

Infrastructure / Persistence
      ↓
Application
      ↓
Domain
```

Key rule:

- The Domain layer must not depend on Infrastructure, Data, ASP.NET Core, or EF Core.
- Application code may depend on the Domain abstractions.
- Infrastructure implements interfaces defined by the domain or application.
- The entry project composes services and configures dependency injection.

---

## Workflow

### 1. Identify the current layer boundaries

Review the project structure and classify each project by responsibility:

- Domain: entities, value objects, domain rules, interfaces, DTOs owned by the domain
- Data/Persistence: DbContext, migrations, persistence models, EF mapping
- Infrastructure: implementations of external concerns such as auth, email, file storage, services
- Application/API: controllers, startup, DI registration, request handling

Look for violations such as:

- Data or Identity classes living in the Domain project
- EF Core packages referenced from the Domain project
- controllers doing business logic or database work
- generic helper/service classes duplicated across multiple projects
- startup logic living outside the web entry project

### 2. Fix the dependency direction

Move code so dependencies point inward:

- Domain owns business contracts and core models
- Infrastructure implements those contracts
- Application composition wires them together
- Controllers depend on interfaces, not concrete implementations

If a class is using EF Core, Identity, or ASP.NET framework packages directly, it likely belongs outside the Domain layer.

### 3. Move composition to the app layer

Use the web app entry project as the composition root.

Examples:

- Program.cs should configure the application pipeline
- extension methods should register services
- infrastructure registration should be called from the app layer
- runtime configuration such as JWT, authentication, and authorization should be wired at app startup

Avoid registering services directly in Domain or in random extension files unrelated to the app entrypoint.

### 4. Remove legacy and repeated code

After refactoring, delete anything that is stale:

- old namespace paths and duplicate DTOs
- dead helper/service folders no longer referenced
- duplicate model classes that survived the migration
- obsolete extension methods and unused registration code
- stale using directives and imports

Cleanup rule:

- remove code only when it is truly unused or inconsistent with the final layer boundary
- do not reintroduce old coupling while cleaning the project

### 5. Normalize project references

Ensure each project references only the dependencies it truly needs.

Typical pattern:

- Domain references no infrastructure packages
- Infrastructure references Domain and required external libraries
- Web app references Infrastructure and Application/Domain as needed
- Tests reference the project under test and required mocking libraries

### 6. Validate the result

Use a build as the final quality gate.

Required checks:

- solution compiles successfully
- no stale namespace errors remain
- no missing concrete service implementations remain
- no dead imports or unused legacy files remain
- project dependencies align with the intended architecture

---

## Quality checklist

Before considering the refactor complete, confirm all of the following:

- [ ] Domain does not reference EF Core, ASP.NET Core, or external infrastructure packages
- [ ] Controllers are thin and do not contain business logic
- [ ] Application composition happens in the entry project
- [ ] Infrastructure implements contracts defined by the Domain or Application layer
- [ ] No duplicate or stale DTOs/models/helpers remain
- [ ] Unused using directives and dead files are removed
- [ ] The solution builds successfully
- [ ] Tests still compile and validate the intended behavior
- [ ] Dependency flow is inward and consistent

---

## Common violations to catch

- Domain classes using IdentityUser, AppDbContext, or Entity Framework models
- services using legacy namespaces from a previous project layout
- startup configuration split across multiple projects
- infrastructure registration done in the wrong layer
- duplicated DTOs under multiple namespaces
- controllers manually doing logic that should be in services or handlers
- build errors caused by stale references from a partial refactor

---

## Example review prompt

Use prompts like:

- Review this ASP.NET Core solution for Clean Architecture violations.
- Identify the layer boundary violations and fix the dependency direction.
- Move composition root logic into the web app and remove dead code.
- Remove stale DTOs, unused usings, and legacy service references.
- Validate that the solution builds after the refactor.

---

## Related customization ideas

Create additional skills or instructions for:

- ASP.NET Core Clean Architecture review checklist
- .NET project dependency audit
- .NET refactor verification checklist
- backend build validation for layered solutions
- service registration and composition root review
