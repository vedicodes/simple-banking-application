# Microservices Assignment — Banking Application MVP

**Date:** 22 June 2024  
**Version:** v1

---

## Overview

Build an **MVP for a banking application** using a **microservices architecture**.

The solution must support the banking process through the services and supporting components described below.

---

## Core Services

### 1. Customer Management Service

| # | Endpoint | Description |
|---|----------|-------------|
| a | Add customer | Create a new customer |
| b | Get all Customers | Retrieve the list of all customers |
| c | Get single Customer Details | Retrieve details of one customer |
| d | Update Customer Details | Update an existing customer |
| e | Delete Customer | Delete a customer. **Must also delete the associated customer account** from the Account Management Service |

### 2. Account Management Service

| # | Endpoint | Description |
|---|----------|-------------|
| a | Add Money to account | Deposit money. **Must first validate** that the customer details passed in the request are valid |
| b | Withdraw money from account | Withdraw money. **Must first validate** that the customer details passed in the request are valid |
| c | Get Account details | Return account details **plus related customer details** |
| d | Delete Account | Delete an account |

---

## Supporting Components (Required)

1. **API Gateway**  
   Single entry point for external clients.

2. **Service Registration & Discovery**  
   Services must register themselves and discover each other.

3. **Centralized Configuration Management**  
   Shared / externalized configuration for the services.

---

## Cross-Cutting Concerns

- **Exception handling** — Consistent and proper error handling across services.
- **Centralized configuration management** — Configuration should not be solely local to each service.

---

## Deliverables

- **Simple write-up** explaining:
  - How to run the microservices
  - Sample URLs to hit each of the service endpoints
- **Source code** for all microservices and supporting components
- **Do not upload** the `target` directory (or equivalent build output folders) for any of the microservices

---

## Guidelines

1. Take **relevant assumptions** while implementing the microservices.
2. The solution **must build / compile and run**.
3. Follow **standard coding guidelines**.
4. **Integration with a database is not mandatory** (in-memory storage is acceptable for the MVP).

---

## Key Interactions

- Account service must validate the customer before Add Money or Withdraw.
- Get Account Details must include related customer details.
- Deleting a customer must also delete the associated account.

---

## Sample Endpoint Structure (for reference)

All external calls should preferably go through the API Gateway.

**Customer Service (examples)**  
- `POST   /customers`  
- `GET    /customers`  
- `GET    /customers/{id}`  
- `PUT    /customers/{id}`  
- `DELETE /customers/{id}`

**Account Service (examples)**  
- `POST   /accounts/{id}/deposit`  
- `POST   /accounts/{id}/withdraw`  
- `GET    /accounts/{id}`  
- `DELETE /accounts/{id}`

(Exact routes and payloads can be refined based on assumptions made during implementation.)
