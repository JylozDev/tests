namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassConfig
{
	[CompilerGenerated]
	private readonly int <MaxPoints>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsEnabled>k__BackingField; //Field offset: 0x14

	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxPoints
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public BattlePassConfig(int maxPoints, bool isEnabled) { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public int get_MaxPoints() { }

}

