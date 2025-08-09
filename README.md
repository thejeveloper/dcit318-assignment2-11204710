# C# OOP Demonstration

This project demonstrates **Object-Oriented Programming (OOP)** principles in C#, including **Inheritance**, **Abstract Classes**, and **Interfaces**, all combined in one application.  
The program is organized into separate namespaces to avoid naming conflicts and to clearly separate each concept.

---

## Overview

This project contains:

- **Inheritance**: Shows how classes can derive from a base class and override its methods.
- **Abstract Classes**: Demonstrates the use of abstract classes and methods to enforce implementation in derived classes.
- **Interfaces**: Illustrates how interfaces define a contract that classes must fulfill.

The `Main` method in the `Program` class runs all examples sequentially.

---

## Code Concepts

### Inheritance
- **Base class:** `Animal`
- **Derived classes:** `Dog`, `Cat`
- Uses `virtual` and `override` to allow specialized implementations of the `MakeSound()` method.

**Example Output:**

### Abstract Classes
- **Abstract class:** `Shape`
- **Derived classes:** `Circle`, `Rectangle`
- Implements `GetArea()` differently depending on the shape type.

**Example Output:**

### Interfaces
- **Interface:** `IMovable`
- **Classes:** `Car`, `Bicycle`
- Both implement the `Move()` method defined by the interface.

**Example Output:**

- **Namespaces used:**
  - `InheritanceExample`
  - `AbstractClassesExample`
  - `InterfacesExample`

---

## How to Run

1. Clone this repository.
2. Open it in **Visual Studio** or **VS Code**.
3. Build and run with:
   ```bash
   dotnet run
