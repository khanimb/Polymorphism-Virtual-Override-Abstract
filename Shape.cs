using System;

namespace Polymorphism_Virtual_Override_Abstract
{
    public abstract class Shape
    {
        // Each concrete shape must provide its own area calculation
        public abstract double CalculateArea();
    }
}