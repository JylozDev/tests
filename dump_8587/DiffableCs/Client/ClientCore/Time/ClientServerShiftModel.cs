namespace ClientCore.Time;

public class ClientServerShiftModel
{
	[CompilerGenerated]
	private readonly ICountAverageValue <AverageValue>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ISmoothValue <SmoothValue>k__BackingField; //Field offset: 0x18

	public ICountAverageValue AverageValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ISmoothValue SmoothValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClientServerShiftModel(int averageValuesCount, INow now, float valueInTimeChangeSpeed) { }

	public static long CalculateShift(long serverTs, long clientTs, long rtt) { }

	[CompilerGenerated]
	public ICountAverageValue get_AverageValue() { }

	[CompilerGenerated]
	public ISmoothValue get_SmoothValue() { }

}

