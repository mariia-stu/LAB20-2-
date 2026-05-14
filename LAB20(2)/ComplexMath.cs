using System;

namespace LAB20
{
    public static class ComplexMath
    {
        public static TrigNumber ToTrigForm(ComplexNumber number)
        {
            double radius = Math.Sqrt(number.X * number.X + number.Y * number.Y);

            if (radius == 0)
            {
                throw new ArgumentException("Нульове комплексне число не має визначеного кута.");
            }

            double angle = Math.Atan2(number.Y, number.X);

            return new TrigNumber(radius, angle);
        }
    }
}