namespace Models.References.CharacterLaundering;

[BinarySerializable]
public class CharacterLaunderingConfig
{
	[CompilerGenerated]
	private readonly long <Period>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <DirtyCashPerPeriod>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <DirtyToCleanCashModifier>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <MaxDirtyCashAmount>k__BackingField; //Field offset: 0x20

	public int DirtyCashPerPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float DirtyToCleanCashModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int MaxDirtyCashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long Period
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterLaunderingConfig(long period, int dirtyCashPerPeriod, float dirtyToCleanCashModifier, int maxDirtyCashAmount) { }

	[CompilerGenerated]
	public int get_DirtyCashPerPeriod() { }

	[CompilerGenerated]
	public float get_DirtyToCleanCashModifier() { }

	[CompilerGenerated]
	public int get_MaxDirtyCashAmount() { }

	[CompilerGenerated]
	public long get_Period() { }

}

