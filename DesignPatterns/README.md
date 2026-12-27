# Design Patterns Practice

A comprehensive collection of design pattern implementations in C#.

## Patterns Included

### 1. Singleton Design Pattern (01-SingletonDesignPattern)
**Purpose**: Ensure a class has only one instance and provide a global point of access to it.

**Key Features**:
- Thread-safe lazy initialization
- Double-checked locking pattern
- Useful for: Logger, Configuration managers, Database connections

**Example**: Logger class that maintains a single instance across the application

### 2. Factory Design Pattern (02-FactoryDesignPattern)
**Purpose**: Create objects without specifying their exact classes, delegating object creation to a factory method.

**Key Features**:
- Encapsulation of object creation
- Loose coupling between client and concrete classes
- Easy to extend with new types

**Example**: ShapeFactory creates different shape objects (Circle, Rectangle, Square)

---

## Running the Projects

Each pattern has its own project folder. To run:

```bash
cd Labs/DesignPatterns/01-SingletonDesignPattern
dotnet run

cd Labs/DesignPatterns/02-FactoryDesignPattern
dotnet run
```

## Learning Objectives

- Understand when and why to use each design pattern
- Implement patterns in a real-world context
- Learn best practices for each pattern
- Compare advantages and disadvantages

---

**Future Patterns to Add**:
- Abstract Factory
- Builder
- Prototype
- Adapter
- Bridge
- Composite
- Decorator
- Facade
- Flyweight
- Proxy
- Observer
- State
- Strategy
- Template Method
- Visitor
- Chain of Responsibility
- Command
- Interpreter
- Iterator
- Mediator
- Memento
