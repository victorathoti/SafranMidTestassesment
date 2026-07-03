# Technical Assessment

## Objective

Evaluate the candidate's ability to:

- Understand an existing ASP.NET Core Web API codebase.
- Analyze database interactions.
- Identify and resolve performance issues.
- Apply Entity Framework Core best practices.
- Write clean, maintainable code.

---

## Scenario

The application exposes an endpoint that returns users and their associated orders.

The current implementation suffers from performance degradation when the number of users increases.

During testing, retrieving 500 users causes the API response time to increase significantly.

---

## Tasks

### Task 1: Identify the Performance Issue

Review the existing implementation and answer the following:

- What is causing the performance issue?
- Which part of the code is responsible?
- How many database queries are executed when retrieving 100 users?

#### Expected Outcome

Candidate should identify:

- N+1 Query Problem
- Excessive database round trips
- Impact on application performance

---

### Task 2: Fix the N+1 Query Problem

Optimize the implementation to reduce unnecessary database queries.

#### Requirements

- Retrieve users and orders efficiently.
- Minimize database round trips.
- Maintain existing API functionality.

#### Expected Outcome

Candidate should use one of the following approaches:

- Eager Loading (Include)
- Projection (Select)
- Other valid EF Core optimization techniques

---

### Task 3: Explain the Solution

Provide a brief explanation covering:

- Root cause of the issue.
- Changes made.
- Benefits of the solution.
- Any trade-offs considered.

---

### Task 4: Verify the Improvement

Demonstrate how the improvement was validated.

Examples:

- SQL query logging
- EF Core logging
- Query count comparison
- Performance measurements

#### Expected Outcome

Candidate should show evidence that:

- Query count was reduced.
- API performance improved.

---

## Bonus Tasks

### Bonus 1: Pagination

Implement pagination for the Users endpoint.

Example:

GET /api/users?page=1&pageSize=20

---

### Bonus 2: Filtering

Add support for filtering users by name.

Example:

GET /api/users?search=john

---

### Bonus 3: AsSplitQuery

Explain when AsSplitQuery() should be used and how it differs from Include().

---

## Evaluation Criteria

- Problem Identification – 20%
- EF Core Knowledge – 25%
- Solution Quality – 25%
- Code Quality – 15%
- Performance Validation – 15%

---

## Deliverables

1. Updated source code.
2. Brief explanation document (SOLUTION.md).
3. Screenshots or logs demonstrating improvement.
4. Any additional assumptions or considerations.

---

## Expected Time

- 45–60 Minutes for core tasks.
- 90 Minutes including bonus tasks.
