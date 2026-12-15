namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassRepeatableRewardDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public BattlePassRandomItemDescription randomItem; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal BattlePassRandomItemDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <Price>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<BattlePassRandomItemDescription> <RandomItemFunc>k__BackingField; //Field offset: 0x18

	public int Price
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public BattlePassRandomItemDescription RandomItem
	{
		 get { } //Length: 37
	}

	public Func<BattlePassRandomItemDescription> RandomItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePassRepeatableRewardDescription(int price, Func<BattlePassRandomItemDescription> randomItemFunc) { }

	[CompilerGenerated]
	public int get_Price() { }

	public BattlePassRandomItemDescription get_RandomItem() { }

	[CompilerGenerated]
	public Func<BattlePassRandomItemDescription> get_RandomItemFunc() { }

	public static BattlePassRepeatableRewardDescription New(int price, BattlePassRandomItemDescription randomItem) { }

}

