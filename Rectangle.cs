using System;

namespace Polymorphism_Virtual_Override_Abstract
{
    public class Rectangle : Shape
    {
        private double _height;
        private double _width;

        public double Height
        {
            get => _height;
            set
            {
                if (value <= 0)
                    throw new Exception("Height 0-dan böyük olmalıdır!");
                _height = value;
            }
        }

        public double Width
        {
            get => _width;
            set
            {
                if (value <= 0)
                    throw new Exception("Width 0-dan böyük olmalıdır!");
                _width = value;
            }
        }

        public Rectangle(double height, double width)
        {
            Height = height;
            Width = width;
        }

        public override double CalculateArea() => Height * Width;

        public override string ToString() => $"Rectangle ({Width} × {Height})";
    }
}