namespace Models.References.Cargo;

[BinarySerializable]
public class ChargedCargoCollectRewardDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CargoDescription> <CargoForConversionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <RewardItemFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <MinRewardItemsCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <MaxRewardItemsCount>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly int <BonusRewardMinCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <BonusRewardMaxCount>k__BackingField; //Field offset: 0x3C

	public int BonusRewardMaxCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int BonusRewardMinCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CargoDescription CargoForConversion
	{
		 get { } //Length: 37
	}

	public Func<CargoDescription> CargoForConversionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxRewardItemsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MinRewardItemsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InventoryItemDescription RewardItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> RewardItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChargedCargoCollectRewardDescription(string id, int index, Func<CargoDescription> cargoForConversionFunc, Func<InventoryItemDescription> rewardItemFunc, int minRewardItemsCount, int maxRewardItemsCount, int bonusRewardMinCount, int bonusRewardMaxCount) { }

	[CompilerGenerated]
	public int get_BonusRewardMaxCount() { }

	[CompilerGenerated]
	public int get_BonusRewardMinCount() { }

	public CargoDescription get_CargoForConversion() { }

	[CompilerGenerated]
	public Func<CargoDescription> get_CargoForConversionFunc() { }

	[CompilerGenerated]
	public int get_MaxRewardItemsCount() { }

	[CompilerGenerated]
	public int get_MinRewardItemsCount() { }

	public InventoryItemDescription get_RewardItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_RewardItemFunc() { }

}

