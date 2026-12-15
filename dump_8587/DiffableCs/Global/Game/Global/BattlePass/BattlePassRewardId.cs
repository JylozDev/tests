namespace Game.Global.BattlePass;

[IsReadOnly]
public struct BattlePassRewardId : IEquatable<BattlePassRewardId>
{
	[CompilerGenerated]
	private readonly BattlePassRewardType <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <Index>k__BackingField; //Field offset: 0x4

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BattlePassRewardType Type
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public BattlePassRewardId(BattlePassRewardType type, int index) { }

	public override bool Equals(BattlePassRewardId other) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_Index() { }

	[CompilerGenerated]
	public BattlePassRewardType get_Type() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(BattlePassRewardId left, BattlePassRewardId right) { }

	public static bool op_Inequality(BattlePassRewardId left, BattlePassRewardId right) { }

	public virtual string ToString() { }

}

