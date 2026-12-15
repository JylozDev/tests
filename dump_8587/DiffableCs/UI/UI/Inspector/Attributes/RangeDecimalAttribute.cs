namespace UI.Inspector.Attributes;

public class RangeDecimalAttribute : PropertyAttribute
{
	[CompilerGenerated]
	private readonly float <Min>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <Max>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <Decimals>k__BackingField; //Field offset: 0x20

	public int Decimals
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float Max
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Min
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public RangeDecimalAttribute(float min, float max, int decimals = 1) { }

	[CompilerGenerated]
	public int get_Decimals() { }

	[CompilerGenerated]
	public float get_Max() { }

	[CompilerGenerated]
	public float get_Min() { }

}

