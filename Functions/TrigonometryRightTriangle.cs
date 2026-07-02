global using static TrigonometryRightTriangle;
internal static class TrigonometryRightTriangle
{
	internal static Dictionary<String, Double> Known_ab(double Measure_a, double Measure_b)
	{
		double c = Math.Sqrt(Math.Pow(Measure_a, 2) + Math.Pow(Measure_b, 2));
		double A = RadToDeg(Math.Atan(Measure_a / Measure_b));
		double B = RadToDeg(Math.Atan(Measure_b / Measure_a)); ;
		var values = new Dictionary<String, Double> { { "c", c }, { "A", A }, { "B", B } };
		return values;
	}
	internal static Dictionary<String, Double> Known_ac(double Measure_a, double Measure_c)
	{
		double b = Math.Sqrt(Math.Pow(Measure_c, 2) - Math.Pow(Measure_a, 2));
		double A = RadToDeg(Math.Asin(Measure_a / Measure_c));
		double B = RadToDeg(Math.Acos(Measure_a / Measure_c)); ;
		var values = new Dictionary<String, Double> { { "b", b }, { "A", A }, { "B", B } };
		return values;
	}
	internal static Dictionary<String, Double> Known_bc(double Measure_b, double Measure_c)
	{
		double a = Math.Sqrt(Math.Pow(Measure_c, 2) - Math.Pow(Measure_b, 2));
		double A = RadToDeg(Math.Acos(Measure_b / Measure_c));
		double B = RadToDeg(Math.Asin(Measure_b / Measure_c));
		var values = new Dictionary<String, Double> { { "a", a }, { "A", A }, { "B", B } };
		return values;
	}
	internal static Dictionary<String, Double> Known_cA(double Measure_c, double Angle_A)
	{
		double a = Measure_c * Math.Sin(DegToRad(Angle_A));
		double b = Measure_c * Math.Cos(DegToRad(Angle_A));
		double B = 90 - Angle_A;
		var values = new Dictionary<String, Double> { { "a", a }, { "b", b }, { "B", B } };
		return values;
	}
	internal static Dictionary<String, Double> Known_cB(double Measure_c, double Angle_B)
	{
		double a = Measure_c * Math.Cos(DegToRad(Angle_B));
		double b = Measure_c * Math.Sin(DegToRad(Angle_B));
		double A = 90 - Angle_B;
		var values = new Dictionary<String, Double> { { "a", a }, { "b", b }, { "A", A } };
		return values;
	}
	internal static Dictionary<String, Double> Known_aB(double Measure_a, double Angle_B)
	{
		double b = Measure_a * Math.Tan(DegToRad(Angle_B));
		double c = Measure_a / Math.Cos(DegToRad(Angle_B));
		double A = 90 - Angle_B;
		var values = new Dictionary<String, Double> { { "b", b }, { "c", c }, { "A", A } };
		return values;
	}
	internal static Dictionary<String, Double> Known_bA(double Measure_b, double Angle_A)
	{
		double a = Measure_b * Math.Tan(DegToRad(Angle_A));
		double c = Measure_b / Math.Cos(DegToRad(Angle_A));
		double B = 90 - Angle_A;
		var values = new Dictionary<String, Double> { { "a", a }, { "c", c }, { "B", B } };
		return values;
	}
	internal static Dictionary<String, Double> Known_Aa(double Angle_A, double Measure_a)
	{
		double b = Measure_a / Math.Tan(DegToRad(Angle_A));
		double c = Measure_a / Math.Sin(DegToRad(Angle_A));
		double B = 90 - Angle_A;
		var values = new Dictionary<String, Double> { { "b", b }, { "c", c }, { "B", B } };
		return values;
	}
	internal static Dictionary<String, Double> Known_bB(double Measure_b, double Angle_B)
	{
		double a = Measure_b / Math.Tan(DegToRad(Angle_B));
		double c = Measure_b / Math.Sin(DegToRad(Angle_B));
		double A = 90 - Angle_B;
		var values = new Dictionary<String, Double> { { "a", a }, { "c", c }, { "A", A } };
		return values;
	}
}