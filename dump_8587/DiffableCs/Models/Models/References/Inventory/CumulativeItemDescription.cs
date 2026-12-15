namespace Models.References.Inventory;

[BinarySerializable]
public class CumulativeItemDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CumulativeItemTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxPointsAmount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemForConversionFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<RobberAuthorityLevelDescription> <RequiredAuthorityLevelFunc>k__BackingField; //Field offset: 0x38

	public InventoryItemDescription ItemForConversion
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemForConversionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxPointsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RobberAuthorityLevelDescription RequiredAuthorityLevel
	{
		 get { } //Length: 37
	}

	public Func<RobberAuthorityLevelDescription> RequiredAuthorityLevelFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CumulativeItemTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<CumulativeItemTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CumulativeItemDescription(string id, int index, Func<CumulativeItemTypeDescription> typeFunc, int maxPointsAmount, Func<InventoryItemDescription> itemForConversionFunc, Func<RobberAuthorityLevelDescription> requiredAuthorityLevelFunc) { }

	public InventoryItemDescription get_ItemForConversion() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemForConversionFunc() { }

	[CompilerGenerated]
	public int get_MaxPointsAmount() { }

	public RobberAuthorityLevelDescription get_RequiredAuthorityLevel() { }

	[CompilerGenerated]
	public Func<RobberAuthorityLevelDescription> get_RequiredAuthorityLevelFunc() { }

	public CumulativeItemTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<CumulativeItemTypeDescription> get_TypeFunc() { }

}

