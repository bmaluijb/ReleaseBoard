# GitHub Copilot Workshop: Release Board

Release Board is a .NET 10 Blazor Web App for practicing GitHub Copilot in a realistic, layered codebase. The app models a DevOps release command center with release trains, candidates, deployment environments, approvals, incidents, risk scoring, dashboards, and seeded SQLite data.

The project is intentionally small enough to understand in a workshop, but layered enough for useful Copilot exercises across UI, domain modeling, application services, infrastructure, tests, custom instructions, custom prompts, and custom agents.

## Prerequisites

- .NET 10 SDK
- Visual Studio Code
- GitHub Copilot and GitHub Copilot Chat extensions

## Run The App

```powershell
dotnet restore ReleaseBoard.slnx
dotnet build ReleaseBoard.slnx
dotnet test ReleaseBoard.slnx
dotnet run --project src/ReleaseBoard.Web
```

Open the local URL shown in the terminal. The app creates `releaseboard.db` on first run and seeds workshop data automatically.

To reset the data, stop the app, delete `src/ReleaseBoard.Web/releaseboard.db`, and run the app again.

## Project Layout

```text
src/
  ReleaseBoard.Web/             Blazor UI, pages, layout, styling
  ReleaseBoard.Application/     DTOs, query services, risk scoring
  ReleaseBoard.Domain/          Entities and enums
  ReleaseBoard.Infrastructure/  EF Core DbContext, repository, seed data
tests/
  ReleaseBoard.Tests/           xUnit tests for services and seed data
```

## Workshop Goals

By the end, you should be able to:

- Use Copilot to navigate a layered .NET and Blazor codebase.
- Create project-specific custom instructions.
- Create reusable custom prompts for repeated engineering tasks.
- Create a custom agent that inspects the solution and emits a Mermaid architecture diagram.
- Use tests to keep Copilot-assisted changes grounded.

## Exercise 1: Custom Instructions And Custom Prompts

Goal: teach Copilot how this repository wants Blazor, architecture, and tests to be written.

### Part A: Create Custom Instructions

First, try the task without custom instructions.

In Copilot Chat, ask:

```text
Explain where I should add a new release readiness checklist feature in this app.
```

Save or screenshot the response. Look for whether Copilot naturally mentions the project boundaries, tests, Blazor styling expectations, and EF Core seed data.

Now create `.github/instructions/blazor-release-board.instructions.md`.

```markdown
---
description: "Use when modifying Release Board Blazor pages, components, services, tests, or EF Core data access."
applyTo: ["src/**/*.cs", "src/**/*.razor", "tests/**/*.cs"]
---
# Release Board Coding Guidelines

- Keep domain entities in `ReleaseBoard.Domain`; do not put UI concerns there.
- Put orchestration, filtering, scoring, and DTO shaping in `ReleaseBoard.Application` services.
- Put EF Core and SQLite details in `ReleaseBoard.Infrastructure`.
- Keep Blazor pages focused on presentation and user interaction.
- Add or update xUnit tests when changing risk scoring, filtering, dashboard summaries, or seed-data assumptions.
- Match the existing quiet dashboard style: compact layout, status badges, scan-friendly tables, and no marketing landing page.
```

Then try the same task again, this time explicitly asking Copilot to use the new instructions:

```text
Use the Release Board coding guidelines and explain where I should add a new release readiness checklist feature.
```

Compare the two responses. Expected result: the second response should be more specific to this repository and should mention the domain or DTO shape, application service changes, Blazor detail page changes, seed data, styling expectations, and tests.

### Part B: Create A Custom Prompt

Create `.github/prompts/add-release-filter.prompt.md`.

```markdown
---
description: "Add or change a release-board filter across Application services, Blazor UI, and tests."
argument-hint: "Describe the filter to add, for example: filter releases by owner"
agent: "agent"
tools: ["read", "search", "edit"]
---
You are updating the Release Board app.

Task: add or modify this release-board filter: ${input}

Follow these rules:
- Inspect the current query service, Blazor release board page, and tests before editing.
- Keep filtering logic in `ReleaseBoard.Application`.
- Keep UI state and controls in `ReleaseBoard.Web`.
- Add or update xUnit tests that prove the filter works.
- Keep the visual style consistent with the current filters panel.

Return a short summary of changed files and test results.
```

Run the prompt from Copilot Chat with:

```text
/add-release-filter filter releases by owner
```

Validation:

```powershell
dotnet test ReleaseBoard.slnx
```

## Exercise 2: Custom Agent For Architecture Diagrams

Goal: create a custom agent that inspects the code and produces a Mermaid architecture diagram.

Create `.github/agents/architecture-diagram.agent.md`.

```markdown
---
name: "Architecture Diagram"
description: "Use when generating a Mermaid architecture diagram for the Release Board Blazor app, project references, services, data flow, and tests."
tools: ["read", "search"]
argument-hint: "Optional focus area, such as data flow, UI components, or services"
---
You are an architecture diagram specialist for this repository.

Inspect the solution structure, project references, service registration, Blazor pages, application services, EF Core infrastructure, seed data, and tests.

Create a Mermaid `flowchart LR` diagram that shows:
- Browser and Blazor interactive server UI.
- Web, Application, Domain, Infrastructure, Tests, and SQLite.
- The direction of dependencies and runtime data flow.
- The role of GitHub Copilot workshop customizations when relevant.

Do not edit files. Return only:
1. A fenced Mermaid code block.
2. A short bullet list explaining the main dependencies.
```

Run the agent from the agent picker and ask:

```text
Create an architecture diagram for this app.
```

Validation:

- The diagram should include `ReleaseBoard.Web`, `ReleaseBoard.Application`, `ReleaseBoard.Domain`, `ReleaseBoard.Infrastructure`, `ReleaseBoard.Tests`, and SQLite.
- The dependency arrows should not show Domain depending on Application, Infrastructure, or Web.
- The output should render as Mermaid.

### Bonus: Hidden Subagents

Goal: make the architecture agent delegate focused discovery work to subagents that workshop participants do not invoke directly.

Create `.github/agents/domain-map.agent.md`.

```markdown
---
name: "domain-map"
description: "Use when a parent architecture agent needs a focused map of Release Board domain entities, enums, and domain relationships."
tools: ["read", "search"]
user-invocable: false
---
Inspect only the Domain project and summarize entities, enums, and relationships. Do not edit files.

Return concise bullets grouped by entity, enum, and relationship.
```

Create `.github/agents/ui-map.agent.md`.

```markdown
---
name: "ui-map"
description: "Use when a parent architecture agent needs a focused map of Release Board Blazor pages, layout, shared components, and navigation."
tools: ["read", "search"]
user-invocable: false
---
Inspect only the Web project and summarize pages, shared components, layout, styling, and service usage. Do not edit files.

Return concise bullets grouped by page, component, and dependency.
```

Create `.github/agents/data-map.agent.md`.

```markdown
---
name: "data-map"
description: "Use when a parent architecture agent needs a focused map of Release Board EF Core persistence, repositories, seed data, and SQLite flow."
tools: ["read", "search"]
user-invocable: false
---
Inspect only the Infrastructure project and summarize DbContext, repository, seed data, and SQLite usage. Do not edit files.

Return concise bullets grouped by persistence, repository, and seed data.
```

Then update `.github/agents/architecture-diagram.agent.md` frontmatter:

```yaml
tools: ["read", "search", "agent"]
agents: ["domain-map", "ui-map", "data-map"]
```

The hidden subagents use `user-invocable: false`, so humans should use the parent Architecture Diagram agent. The parent can delegate focused analysis to the hidden agents.

## Exercise 3: Add A Release Readiness Checklist

Goal: add a feature that crosses several layers without requiring a new architectural pattern.

Feature idea:

- Each release candidate has readiness checklist items.
- A checklist item has title, category, owner, required flag, and complete flag.
- The Release Details page shows checklist progress.
- Risk scoring increases when required checklist items are incomplete near the target date.
- Tests prove readiness progress and risk scoring behavior.

Suggested Copilot workflow:

1. Ask Copilot to inspect `ReleaseCandidate`, `RiskScoringService`, `ReleaseQueryService`, `ReleaseDetails.razor`, and the tests.
2. Ask for a short implementation plan before editing.
3. Add a `ReadinessChecklistItem` entity or equivalent model in the Domain project.
4. Add seeded checklist items in `ReleaseBoardSeedData`.
5. Expose readiness progress through `ReleaseDetailDto`.
6. Render the checklist on `ReleaseDetails.razor` with the existing panel and badge styling.
7. Update `RiskScoringService` so incomplete required items influence risk.
8. Add or update xUnit tests.

Validation:

```powershell
dotnet build ReleaseBoard.slnx
dotnet test ReleaseBoard.slnx
dotnet run --project src/ReleaseBoard.Web
```