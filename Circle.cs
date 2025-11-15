using System;

namespace Polymorphism_Virtual_Override_Abstract
{
    public class Circle : Shape
    {
        private double _radius;

        public double Radius
        {
            get => _radius;
            set
            {
                if (value <= 0)
                    throw new Exception("Radius 0-dan böyük olmalıdır!");
                _radius = value;
            }
        }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double CalculateArea() => Math.PI * Radius * Radius;

        public override string ToString() => $"Circle (Radius: {Radius})";
    }
}