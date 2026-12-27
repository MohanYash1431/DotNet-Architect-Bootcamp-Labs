namespace FactoryDesignPattern
{
    /// <summary>
    /// Factory class to create different shape objects
    /// </summary>
    public class ShapeFactory
    {
        /// <summary>
        /// Factory method to create shapes based on type
        /// </summary>
        public static IShape CreateShape(string shapeType)
        {
            return shapeType.ToLower() switch
            {
                "circle" => new Circle(),
                "rectangle" => new Rectangle(),
                "square" => new Square(),
                _ => throw new ArgumentException($"Unknown shape type: {shapeType}")
            };
        }
    }
}
