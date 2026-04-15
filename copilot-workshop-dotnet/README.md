# Copilot Workshop API: Production-Ready Refactor

This project is a comprehensive refactor of a "messy" legacy .NET API into a high-quality, production-ready system. It demonstrates best practices in **Clean Architecture**, **Security Hardening**, and **Test-Driven Development (TDD)**.

---

## 🛠 Project Overview
The initial codebase was a single-controller "Fat Controller" application with multiple logical bugs, security vulnerabilities, and no test coverage. I have transformed it into a **3-Tier Layered Architecture** that is scalable, secure, and fully verified.

### Core Technologies
- **Backend**: ASP.NET Core 10.0
- **Testing**: xUnit, Moq
- **Design Patterns**: Repository Pattern, Service Pattern, DTOs, Dependency Injection, Middleware.

---

## 🛑 Initial State: Key Issues & Bug List
Before the refactor, the following critical issues were identified:

1. **Architectural Debt**:
   - Monolithic Controller handling validation, business logic, and data access.
   - Tight coupling to an in-memory `FakeOrderStore`.
   - No separation of concerns (Presentation mixed with Persistence).

2. **Logical Bugs**:
   - **Case Sensitivity**: Status filtering was brittle (e.g., `status=paid` vs `status=PAID`).
   - **Inconsistent Responses**: API returned internal domain models instead of DTOs.
   - **Manual Parsing**: Fragile manual GUID and string-to-enum parsing throughout.

3. **Security Vulnerabilities**:
   - **Weak Validation**: Email check only used `Contains("@")`.
   - **Numerical Risks**: No checks for negative prices or unrealistic quantities.
   - **Information Disclosure**: Stack traces leaked during unhandled exceptions.
   - **XSS Risk**: No sanitization of string inputs (SKU, Email).

---

## ✅ Transformational Changes

### 1. Architectural Improvements (3-Tier)
I decoupled the system into logical layers:
- **Presentation**: Thin `OrdersController` for HTTP routing.
- **Service Layer**: `OrderService` for complex business logic and calculations.
- **Persistence Layer**: `OrderRepository` for thread-safe data abstraction.
- **Validation Layer**: `OrderValidator` for centralized, reusable rules.

### 2. Security Hardening
- **Global Exception Handling**: Added middleware to catch all exceptions and return safe, standardized JSON responses (preventing stack trace leaks).
- **Advanced Validation**: Replaced weak checks with robust Regex for emails and strict range checks (Price >= 0, Qty > 0).
- **Anti-XSS Sanitization**: All incoming text fields are now sanitized (HTML tag removal and encoding) before persistence.

### 3. Feature Enhancements
- **Promotion System**: Implemented a discount code feature (`COV10`) that applies a 10% reduction to the order total.
- **Enhanced Response Payload**: Restored the full `Items` collection and added visibility for `DiscountAmount` and `AppliedDiscountCode` in the final API response.

---

## 🧪 Testing Strategy
A comprehensive testing suite was developed to ensure 100% reliability:

- **Unit Tests (17 Cases)**:
  - Verified total calculations with/without discounts.
  - Verified HTML sanitization and Anti-XSS logic.
  - Verified edge cases (empty lists, null emails, extreme values).
- **Integration Tests (4 Scenarios)**:
  - Verified full `POST` -> `GET` lifecycle.
  - Verified `404 Not Found` for missing resources.
  - Verified `400 Bad Request` for invalid payloads.

---

## 🚀 How to Run & Verify

1. **Restore & Build**:
   ```bash
   dotnet restore
   dotnet build
   ```

2. **Run Tests**:
   ```bash
   dotnet test
   ```

3. **Launch API**:
   ```bash
   dotnet run --project src/Workshop.Api
   ```

---

## 📄 Related Documentation
- **[AuditReport.md](AuditReport.md)**: Detailed side-by-side comparison of "Initial" vs "After Fixing" states.
- **[TODO.md](TODO.md)**: Chronological checklist of all completed refactoring tasks.

