Console.Write("Enter the radius of the first circle: ");
double radius1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter the radius of the second circle: ");
double radius2 = Convert.ToDouble(Console.ReadLine());

Circle circle1 = new Circle(radius1);
Circle circle2 = new Circle(radius2);

double totalArea = circle1 + circle2;
double areaDifference = circle1 - circle2;

Console.WriteLine($"\nFirst circle area: {circle1.Area:F2}");
Console.WriteLine($"Second circle area: {circle2.Area:F2}");
Console.WriteLine($"Combined area: {totalArea:F2}");
Console.WriteLine($"Area difference: {areaDifference:F2}");

class Circle
{
    public double Radius { get; }
    public double Area => Math.PI * Radius * Radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public static double operator +(Circle circle1, Circle circle2)
    {
        return circle1.Area + circle2.Area;
    }

    public static double operator -(Circle circle1, Circle circle2)
    {
        return Math.Abs(circle1.Area - circle2.Area);
    }
} 