namespace Models.References.BattlePass;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class BattlePassFreeRewardDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public BattlePassRandomItemDescription randomItem; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal BattlePassRandomItemDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <Price>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private readonly InventoryItemWithAmount <Item>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<BattlePassRandomItemDescription> <RandomItemFunc>k__BackingField; //Field offset: 0x20

	public bool IsRandom
	{
		 get { } //Length: 49
	}

	[Nullable(2)]
	public InventoryItemWithAmount Item
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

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

	public BattlePassFreeRewardDescription(int price, InventoryItemWithAmount item, Func<BattlePassRandomItemDescription> randomItemFunc) { }

	public bool get_IsRandom() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public InventoryItemWithAmount get_Item() { }

	[CompilerGenerated]
	public int get_Price() { }

	public BattlePassRandomItemDescription get_RandomItem() { }

	[CompilerGenerated]
	public Func<BattlePassRandomItemDescription> get_RandomItemFunc() { }

	private static BattlePassFreeRewardDescription New(int price, InventoryItemWithAmount item, BattlePassRandomItemDescription randomItem) { }

	public static BattlePassFreeRewardDescription Random(int price, BattlePassRandomItemDescription randomItem) { }

	public static BattlePassFreeRewardDescription Static(int price, InventoryItemDescription item, int amount) { }

}

