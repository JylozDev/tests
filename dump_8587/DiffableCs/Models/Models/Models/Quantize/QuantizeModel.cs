namespace Models.Models.Quantize;

public class QuantizeModel
{
	private readonly float _min; //Field offset: 0x10
	private readonly float _quantizeRangeDividedByLength; //Field offset: 0x14
	private readonly float _lengthDividedByQuantizeRange; //Field offset: 0x18

	public QuantizeModel(float min, float max, int quantizeRange) { }

	public float Dequantize(int quantizedValue) { }

	public int Quantize(float value) { }

}

