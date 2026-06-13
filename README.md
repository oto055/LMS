# Loan Management System API

## Overview

Loan Management System is a RESTful Web API built with **ASP.NET Core 8**, **Entity Framework Core**, and **SQL Server**. The system manages customers, loan applications, repayment schedules, penalties, and payment processing while enforcing business rules through a service-oriented architecture.

The project demonstrates modern backend development practices, including the Repository Pattern, Service Layer, DTOs, FluentValidation, Middleware, Entity Framework Core, and a Rule Pattern–based validation engine.

---

## Features

### Customer Management

* Register new customers
* Store customer personal information
* Maintain and update customer credit scores
* View customer loan history

### Loan Processing

* Create loan applications
* Validate customer eligibility
* Automatic loan approval and rejection
* Monthly payment calculation using the PMT formula
* Automatic amortization schedule generation
* Loan lifecycle management
* Credit score updates based on loan performance

### Payment Processing

* Record loan payments
* Sequential payment allocation
* Partial payment support
* Overpayment handling with refund calculation
* Automatic installment balance updates
* Payment history tracking
* Automatic loan closure after full repayment
* Credit score rewards for successfully closed loans

### Penalty Management

* Detect overdue installments
* Apply fixed penalties directly to loan schedules
* Increase outstanding balances through penalties
* Reduce customer credit scores for overdue loans
* Prevent duplicate penalty application

### Validation & Error Handling

#### Two-Tier Validation Strategy

**Tier 1: FluentValidation**

* API request validation
* Required field validation
* Input format validation
* Non-negative amount validation
* Basic syntactic validation

**Tier 2: Rule Pattern Engine**

* Business rule validation
* Credit score eligibility checks
* Minimum age restrictions
* Active loan limitations
* Database-backed business constraints
* Loan approval and penalty rules

Additional features:

* Global Exception Middleware
* Consistent API responses
* Centralized business rule enforcement

---

## Architecture

The project follows a layered architecture:

```mermaid
flowchart TD
    Controller --> Service
    Service --> Repository
    Repository --> EFCore
    EFCore --> SQLServer
```

### Design Patterns

#### Repository Pattern

Provides abstraction over database access and separates persistence concerns from business logic.

#### Service Layer Pattern

Contains application workflows and business rules.

#### DTO Pattern

Separates API contracts from domain entities.

#### Rule Pattern (Validation Engine)

Encapsulates business rules into independent, reusable classes. Rules such as minimum age validation, credit score requirements, active loan restrictions, and penalty application logic are isolated from service implementations.

Benefits include:

* Improved maintainability
* Better testability
* Reusability of business rules
* Compliance with the Open/Closed Principle

#### Middleware

Handles global exception processing and standardized error responses.

---

## Technologies Used

| Technology            | Purpose            |
| --------------------- | ------------------ |
| ASP.NET Core 8        | Web API Framework  |
| Entity Framework Core | ORM                |
| SQL Server            | Database           |
| FluentValidation      | Request Validation |
| Swagger/OpenAPI       | API Documentation  |
| Dependency Injection  | Service Management |

---

## Domain Models

### Customer

```csharp
Customer
{
    Id
    FirstName
    LastName
    PersonalNumber
    BirthDate
    CreditScore
}
```

### Loan

```csharp
Loan
{
    Id
    CustomerId
    Amount
    InterestRate
    TermMonths
    MonthlyPayment
    Status
    CreatedAt
}
```

### Payment

```csharp
Payment
{
    Id
    LoanId
    Amount
    PaymentDate
}
```

### LoanSchedule

```csharp
LoanSchedule
{
    Id
    LoanId
    DueDate
    PrincipalAmount
    InterestAmount
    TotalInstallment
    PenaltyAmount
    PaidAmount
    RemainingBalance
    IsPaid
}
```

**Note:** Penalties are stored directly within the `LoanSchedule` entity through the `PenaltyAmount` property, reducing query complexity and eliminating the need for additional joins.

---

## Business Rules

### Credit Score Validation

Customers must satisfy the minimum credit score requirement before a loan can be approved.

Applications that do not meet the required threshold may be automatically rejected according to the approval rules implemented within the service layer.

### Credit Score Update Logic

The system dynamically adjusts customer credit scores based on loan performance.

#### Successful Loan Closure

When a customer fully repays a loan, including all installments and penalties:

```text
Loan Status → Closed
Customer Credit Score → +100
```

This rewards responsible repayment behavior and improves future loan eligibility.

#### Overdue Loan Handling

When a loan becomes overdue:

```text
Loan Status → Overdue
Customer Credit Score → -50
```

This penalizes missed obligations and may negatively affect future loan approvals.

### Amortized Monthly Payment Calculation

Monthly payments are calculated using the standard PMT formula:

```text
PMT = P × (r(1+r)^n) / ((1+r)^n − 1)
```

Where:

* P = Loan Amount
* r = Monthly Interest Rate
* n = Number of Months

The calculated monthly payment is stored with the loan and used to generate the repayment schedule.

### Loan Schedule Generation

When a loan is approved, the system automatically generates a complete amortization schedule based on:

* Loan amount
* Interest rate
* Loan term

Each installment contains:

* Due Date
* Principal Amount
* Interest Amount
* Total Installment
* Penalty Amount
* Paid Amount
* Remaining Balance

The generated schedule is persisted in the database and used for repayment tracking.

### Smart Payment Allocation System

The system implements a sequential payment allocation strategy.

When a customer submits a payment:

1. The payment is applied to the oldest unpaid installment first.
2. If the installment is fully covered:

   * The installment is marked as paid.
   * Remaining funds are automatically applied to the next installment.
3. If the payment is insufficient:

   * A partial payment is recorded.
   * The remaining balance stays outstanding.
4. If all installments become fully paid:

   * Loan status changes to `Closed`.
   * Customer credit score increases by 100 points.
5. If the payment exceeds the remaining debt:

   * The excess amount is calculated as a refund.

This mechanism enables automatic debt settlement without requiring customers to manually select installments.

### Loan Closure

When all scheduled installments and penalties have been paid, the loan status is automatically updated to:

```text
Closed
```

The customer also receives a 100-point credit score reward.

### Overdue Loans

If one or more installments remain unpaid after their due date, the loan may be marked as:

```text
Overdue
```

When this occurs:

* A fixed penalty of **20₾** is applied directly to the overdue installment.
* The installment's outstanding balance increases accordingly.
* The customer's credit score decreases by **50 points**.
* Future loan eligibility may be negatively affected.

---

## API Endpoints

### Customer Endpoints

#### Register Customer

```http
POST /api/Customers/CreateCustomer
```

#### Get Customer Loans

```http
GET /api/Customers/loans
```

---

### Loan Endpoints

#### Create Loan Application

```http
POST /api/Loans/CreateApplication
```

#### Get Loan Details

```http
GET /api/Loans/{id}
```

---

### Payment Endpoints

#### Make Payment

```http
POST /api/Payments
```

---

## Database

The application uses **Microsoft SQL Server** with the **Entity Framework Core Code First** approach.

### Database Configuration

Configure the connection string in `appsettings.json` before running migrations:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=LMS_Db;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Create Migration

```bash
dotnet ef migrations add InitialCreate
```

### Update Database

```bash
dotnet ef database update
```

---

## Running the Project

### Clone Repository

```bash
git clone <repository-url>
```

### Restore Packages

```bash
dotnet restore
```

### Configure Database Connection

Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=LMS_Db;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Apply Migrations

```bash
dotnet ef database update
```

### Run Application

```bash
dotnet run
```

Swagger UI will be available at:

```text
https://localhost:<port>/swagger
```

---

## Key Features Summary

* PMT Loan Calculation
* Automatic Amortization Schedule Generation
* Sequential Payment Allocation
* Partial Payment Support
* Overpayment Refund Handling
* Credit Score Based Approval/Rejection
* Credit Score Rewards and Penalties
* Loan Lifecycle Management
* Penalty Management Through LoanSchedule
* Two-Tier Validation Strategy
* Rule Pattern Validation Engine
* Global Exception Handling Middleware
* FluentValidation Integration
* Repository & Service Layer Architecture

---

## Author

Developed as a .NET Web API project demonstrating:

* ASP.NET Core 8
* Entity Framework Core
* Repository Pattern
* Service Layer Architecture
* Rule Pattern Validation Engine
* FluentValidation
* Global Exception Handling
* RESTful API Design
* Loan Repayment Business Logic
* Amortization Schedule Generation
* Payment Allocation Strategies
* Credit Score Management Logic

---
## License

This project is intended for educational and portfolio purposes.