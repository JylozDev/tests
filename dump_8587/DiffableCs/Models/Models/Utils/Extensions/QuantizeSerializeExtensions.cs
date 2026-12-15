namespace Models.Utils.Extensions;

public class QuantizeSerializeExtensions
{

	public QuantizeSerializeExtensions() { }

	public static float Denormalize(float value, float min, float length) { }

	public static float Dequantize(int value, float min, float lengthDividedByQuantizeRange) { }

	public static float Normalize(float value, float min, float length) { }

	public static int Quantize(float value, float min, float quantizeRangeDividedByLength) { }

}

