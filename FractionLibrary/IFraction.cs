namespace FractionLibrary
{
    public interface IFraction
    {
        int Numerator { get; }
        int Denominator { get; }
        IFraction Add(IFraction other);
        IFraction Subtract(IFraction other);
        IFraction Multiply(IFraction other);
        IFraction Divide(IFraction other);
        IFraction Add(int value);
        IFraction Multiply(int value);
    }
}