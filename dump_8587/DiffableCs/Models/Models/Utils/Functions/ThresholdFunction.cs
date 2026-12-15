namespace Models.Utils.Functions;

public class ThresholdFunction
{
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"thresholdSize", "thresholdValue"})]
	private readonly ValueTuple<Int32, Int32>[] <Thresholds>k__BackingField; //Field offset: 0x10

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"thresholdSize", "thresholdValue"})]
	public ValueTuple<Int32, Int32>[] Thresholds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ThresholdFunction(ValueTuple<Int32, Int32>[] thresholds) { }

	public int CalculateValue(int input) { }

	[CompilerGenerated]
	public ValueTuple<Int32, Int32>[] get_Thresholds() { }

}

