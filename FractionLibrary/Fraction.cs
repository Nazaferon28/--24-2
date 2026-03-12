using System;

namespace FractionLibrary
{
    public class Fraction : IFraction
    {
        public int Numerator { get; }
        public int Denominator { get; }

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменник не може бути нулем.");

            int common = GetGCD(Math.Abs(numerator), Math.Abs(denominator));
            int sign = (denominator < 0) ? -1 : 1;

            Numerator = (numerator / common) * sign;
            Denominator = Math.Abs(denominator / common);
        }

        private static int GetGCD(int a, int b) => b == 0 ? a : GetGCD(b, a % b);

        public IFraction Add(IFraction other) =>
            new Fraction(this.Numerator * other.Denominator + other.Numerator * this.Denominator,
                         this.Denominator * other.Denominator);

        public IFraction Subtract(IFraction other) =>
            new Fraction(this.Numerator * other.Denominator - other.Numerator * this.Denominator,
                         this.Denominator * other.Denominator);

        public IFraction Multiply(IFraction other) =>
            new Fraction(this.Numerator * other.Numerator, this.Denominator * other.Denominator);

        public IFraction Divide(IFraction other)
        {
            if (other.Numerator == 0) throw new DivideByZeroException();
            return new Fraction(this.Numerator * other.Denominator, this.Denominator * other.Numerator);
        }

        public IFraction Add(int value) => this.Add(new Fraction(value, 1));
        public IFraction Multiply(int value) => this.Multiply(new Fraction(value, 1));

        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
                return this.Numerator == other.Numerator && this.Denominator == other.Denominator;
            return false;
        }

        public override int GetHashCode() => (Numerator, Denominator).GetHashCode();
        public override string ToString() => $"{Numerator}/{Denominator}";
    }
}