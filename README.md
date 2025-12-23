# Delivery Management System (Minip)

A robust, N-Tier architecture application for managing couriers, orders, and deliveries. Built with **C# .NET 8** and **WPF**.

## 📌 Overview
This system is designed to manage a delivery company's operations. It supports two types of users:
1.  **Administrators**: Manage orders, couriers, and view system statistics.
2.  **Couriers**: View assigned orders, update delivery status, and view history.

## 🏗 Architecture
The solution follows a strict **N-Tier (Layered) Architecture**:

*   **PL (Presentation Layer)**: WPF application with modern UI, relying on `BlApi` for logic. Implements Observer pattern for real-time updates.
*   **BL (Business Logic)**: Core logic engine. Handles calculations (Status, Schedule), constraints, and logical flow.
    *   *Design Patterns*: Singleton, Facade, Observer.
*   **DalApi**: Abstract Interfaces defining the data contracts.
*   **Dal (Data Access Layer)**:
    *   `DalList`: In-memory data storage (for testing/development).
    *   `DalXml`: XML-based persistence layer.
    *   *Design Patterns*: Abstract Factory (for selecting DAL implementation).
*   **Common (DO/BO)**:
    *   `DO` (Data Objects): Raw entities mirroring the data storage.
    *   `BO` (Business Objects): Rich entities with logic status and calculated fields.

## 🚀 Features

### Core Logic
*   **Smart Status Calculation**: Order status (`Open`, `InTreatment`, `Supplied`, `Late`) is derived automatically from delivery history.
*   **Optimized Filtering**: `OrderList` logic allows filtering by status, priority, and risk.
*   **Geocoding & Distance**: Simulation of geocoding and distance calculation (using Haversine formula) to assign the best courier.

### User Interface (PL)
*   **Real-time Updates**: Changes in one window (e.g., "Finish Delivery") automatically reflect in all open windows via the Observer pattern.
*   **Role-Based Access**: Dedicated workflows for Admins vs. Couriers.
*   **Simulator (Stage 7 Base)**: Basic infrastructure for time-based simulation (Clock, Threads).

## 🛠 Getting Started

### Prerequisites
*   Visual Studio 2022
*   .NET 8.0 SDK

### Installation
1.  Clone the repository.
2.  Open `minip.sln`.
3.  Build the solution.
4.  Run the `PL` project.

### Configuration
*   The system uses an XML configuration file located in the `xml` directory (created on first run if using `DalXml`).
*   You can switch between `DalList` and `DalXml` via the `dal-config.xml` (if implemented) or by changing the Factory initialization.

## 🧪 Testing
The solution includes console applications for testing individual layers:
*   `DalTest`: CRUD operations verification.
*   `BlTest`: Business flows verification.

---
**Course Project**: Introduction to Systems Analysis & .NET Development.
