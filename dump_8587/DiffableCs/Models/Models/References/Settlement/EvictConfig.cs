namespace Models.References.Settlement;

[BinarySerializable]
public class EvictConfig
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <PriceItemFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <CastTime>k__BackingField; //Field offset: 0x18

	public long CastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription PriceItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> PriceItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EvictConfig(Func<InventoryItemDescription> priceItemFunc, long castTime) { }

	[CompilerGenerated]
	public long get_CastTime() { }

	public InventoryItemDescription get_PriceItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_PriceItemFunc() { }

}

