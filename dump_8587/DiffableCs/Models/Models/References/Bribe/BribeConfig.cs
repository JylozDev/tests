namespace Models.References.Bribe;

[BinarySerializable]
public class BribeConfig
{
	[CompilerGenerated]
	private readonly int <StepCoinsAmount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxCoinsAmount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly bool <CanSpendRemainder>k__BackingField; //Field offset: 0x18

	public bool CanSpendRemainder
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxCoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int StepCoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public BribeConfig(int stepCoinsAmount, int maxCoinsAmount, bool canSpendRemainder) { }

	[CompilerGenerated]
	public bool get_CanSpendRemainder() { }

	[CompilerGenerated]
	public int get_MaxCoinsAmount() { }

	[CompilerGenerated]
	public int get_StepCoinsAmount() { }

}

