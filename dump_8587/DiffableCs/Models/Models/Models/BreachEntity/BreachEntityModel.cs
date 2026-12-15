namespace Models.Models.BreachEntity;

public class BreachEntityModel
{
	private readonly Func<IEnumerable`1<InventoryItemDescription>> _breachItemsFunc; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <CastTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <BreachDuration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BreachStateEntityModel <BreachStateEntityModel>k__BackingField; //Field offset: 0x28

	public long BreachDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreachStateEntityModel BreachStateEntityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long CastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreachEntityModel(long castTime, long breachDuration, Func<IEnumerable`1<InventoryItemDescription>> breachItemsFunc, BreachStateEntityModel breachStateEntityModel) { }

	[CompilerGenerated]
	public long get_BreachDuration() { }

	[CompilerGenerated]
	public BreachStateEntityModel get_BreachStateEntityModel() { }

	[CompilerGenerated]
	public long get_CastTime() { }

	public IEnumerable<InventoryItemDescription> GetBreachItems() { }

}

