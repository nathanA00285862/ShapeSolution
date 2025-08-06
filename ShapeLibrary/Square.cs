namespace ShapeLibrary
{
    public class Square : IShape
    {
        public double Side { get; set; }

        public Square(double side)
        {
            Side = side;
        }

        public double CalculateArea() => Side * Side;
        public double CalculatePerimeter() => 4 * Side;
    }
}
