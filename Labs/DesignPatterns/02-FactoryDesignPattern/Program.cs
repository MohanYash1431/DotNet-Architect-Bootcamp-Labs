using FactoryDesignPattern;

// Factory Design Pattern Demo
Console.WriteLine("=== Factory Design Pattern Demo ===\n");

// Create different shapes using the factory
IShape circle = ShapeFactory.CreateShape("circle");
IShape rectangle = ShapeFactory.CreateShape("rectangle");
IShape square = ShapeFactory.CreateShape("square");

// Draw each shape
Console.WriteLine("Drawing shapes created by factory:");
circle.Draw();
rectangle.Draw();
square.Draw();

Console.WriteLine("\n=== Benefits of Factory Pattern ===");
Console.WriteLine("1. Encapsulation: Object creation logic is centralized");
Console.WriteLine("2. Flexibility: Easy to add new shape types");
Console.WriteLine("3. Loose Coupling: Client code doesn't depend on concrete classes");
Console.WriteLine("4. Maintainability: Changes to object creation only affect the factory");
