namespace ShapeLibrary
{
    public class Triangle : IShape
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public Triangle(double a, double b, double c)
        {
            A = a; B = b; C = c;
        }

        public double CalculatePerimeter() => A + B + C;

        public double CalculateArea()
        {
            double s = CalculatePerimeter() / 2;
            return Math.Sqrt(s * (s - A) * (s - B) * (s - C)); // Heron's formula
        }
    }
}
