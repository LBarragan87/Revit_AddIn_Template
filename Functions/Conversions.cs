global using static Conversions;
internal static class Conversions
{
	internal static Double FtToMm(double measure)
	{
		return measure * 12 * 25.4;
	}

	internal static Double ftToCm(double measure)
	{
		return measure * 12 * 2.54;
	}

	internal static Double mToFeet(double meters)
	{
		return meters / 0.0254 / 12;
	}

	internal static Double ftToM(double feet)
	{
		return feet * 12 * 0.0254;
	}

	internal static Double ftToIn(double feet)
	{
		return feet * 12;
	}

	internal static Double DegToRad(double degrees)
	{
		return degrees * Math.PI / 180;
	}

	internal static Double RadToDeg(double radians)
	{
		return radians * 180 / Math.PI;
	}
	internal static string FractionalInches(double inches, int maxDenominator = 16)
	{
		if (double.IsNaN(inches) || double.IsInfinity(inches))
		{
			return string.Empty;
		}

		int whole = (int)Math.Truncate(inches);
		double fraction = inches - whole;
		int numerator = (int)Math.Round(fraction * maxDenominator);

		if (numerator == 0)
		{
			return whole.ToString();
		}

		if (numerator == maxDenominator)
		{
			whole += 1;
			numerator = 0;
			return whole.ToString();
		}

		int denominator = maxDenominator;
		int gcd = Gcd(numerator, denominator);
		numerator /= gcd;
		denominator /= gcd;

		if (whole > 0)
		{
			return $"{whole}-{numerator}/{denominator}";
		}

		return $"{numerator}/{denominator}";
	}

	internal static int Gcd(int a, int b)
	{
		a = Math.Abs(a);
		b = Math.Abs(b);
		while (b != 0)
		{
			int temp = b;
			b = a % b;
			a = temp;
		}
		return a;
	}
}
