using System;

namespace Tut2_s29979
{
    public interface IShape
    {
        double CalculateArea();
        double CalculateVolume();
    }
}

namespace Tut2_s29979
{
    public class Sphere : IShape
    {
        private readonly double radius;

        public Sphere(double radius)
        {
            this.radius = radius;
        }

        public double CalculateArea()
        {
            return 4 * Math.PI * Math.Pow(radius, 2);
        }

        public double CalculateVolume()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
        }
    }
}

namespace Tut2_s29979
{
    public class Cylinder : IShape
    {
        private readonly double radius;
        private readonly double height;

        public Cylinder(double radius, double height)
        {
            this.radius = radius;
            this.height = height;
        }

        public double CalculateArea()
        {
            return 2 * Math.PI * radius * (radius + height);
        }

        public double CalculateVolume()
        {
            return Math.PI * Math.Pow(radius, 2) * height;
        }
    }
}

namespace Tut2_s29979
{
    public class Rectangle : IShape
    {
        private readonly double length;
        private readonly double width;

        public Rectangle(double length, double width)
        {
            this.length = length;
            this.width = width;
        }

        public double CalculateArea()
        {
            return length * width;
        }

        public double CalculateVolume()
        {
            
            return 0;
        }
    }
}

namespace Tut2_s29979
{
    public class Cube : IShape
    {
        private readonly double side;

        public Cube(double side)
        {
            this.side = side;
        }

        public double CalculateArea()
        {
            return 6 * Math.Pow(side, 2);
        }

        public double CalculateVolume()
        {
            return Math.Pow(side, 3);
        }
    }
}
