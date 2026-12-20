# CI Architecture — Initial Design Notes

Status: **Learning baseline only. Architecture decisions are not final.**

## Design question

How should the repository validate a proposed change quickly, assess code quality and security, and produce a reliable package without mixing every responsibility into one workflow?

## Candidate responsibilities

```text
Feature branch changes
        |
        v
Integration validation (fast feedback)
        |
        v
Pull request
   |          |
   v          v
Quality     Security
   |          |
   +-----+----+
         |
         v
      Merge to main
         |
         v
     Packaging
         |
         v
  Workflow artifact
```

This is a conceptual learning map, not an implemented trigger design. We will test branch filters, path filters, event behavior, permissions, and required checks before approving the final architecture.

## Deliberately unresolved decisions

- Should Integration CI run on every feature-branch push, pull requests, or both?
- Which checks should block a merge?
- How should scheduled security checks behave?
- Should packaging run only after a trusted push to `main`?
- Which jobs need a write permission, if any?
- Should any work be shared through reusable workflows?

Record the rationale and evidence in `WORKFLOW-RESPONSIBILITIES.md` as the workshop progresses.
