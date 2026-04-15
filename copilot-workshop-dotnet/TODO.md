# Detailed Refactor TODO List

This list maps current issues to planned improvements and logic reuse strategies.

## 1. Foundation & Layering
- [x] **Define Repository Interface**: Abstract `FakeOrderStore` into `IOrderRepository`.
- [x] **Define Service Interface**: Create `IOrderService` to hold all business logic.
- [x] **DI Registration**: Update `Program.cs` to register the new layers.

## 2. Business Logic Refactoring (Service Layer)
- [x] **Centralize Status Filtering**: Use `Enum.TryParse` (Ignore Case).
- [x] **Encapsulate Total Calculation**: Move to Service.
- [x] **Status Transition Rules**: Implement in Service.

## 3. Security & Validation Layer
- [x] **Implement OrderValidator**: Add regex and range checks.
- [x] **Standardize API Responses**: Use `OrderResponse`.

## 4. Feature: Promotion Codes
- [x] **Implement Discounting**: Support `COV10` code.

## 5. Testing & Verification (Initial)
- [x] **New Unit Test Project**: `Workshop.Api.UnitTests`.
- [x] **Test Calculations**: Verify totals and discounts.

## 6. Security Hardening
- [x] **Global Exception Handling**: Implement middleware to prevent stack trace leaks.
- [x] **Input Sanitization**: Strip HTML from string fields (SKU, Email) in `OrderValidator`.
- [x] **Robust Validation**: Enhance email regex and boundary checks for Qty/Price.

## 7. AI-Generated Expanded Tests
- [x] **Unit Tests (Edge Cases)**: Add tests for nulls, empty lists, and extreme numerical values.
- [x] **Integration Tests**: Expand `OrdersEndpoints_SmokeTests` to cover 404s, 400s, and full CRUD flow.
