namespace Models.References.Access;

[BinarySerializable]
public class AccessEntityDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <CastTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <AccessGettingDuration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <AccessResetDuration>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <AccessResetCopSalaryReward>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <AccessItemFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<GrandHeistDescription> <GrandHeistDescriptionFunc>k__BackingField; //Field offset: 0x48

	public long AccessGettingDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription AccessItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> AccessItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int AccessResetCopSalaryReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long AccessResetDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long CastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrandHeistDescription GrandHeistDescription
	{
		 get { } //Length: 37
	}

	public Func<GrandHeistDescription> GrandHeistDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AccessEntityDescription(string id, int index, long castTime, long accessGettingDuration, long accessResetDuration, int accessResetCopSalaryReward, Func<InventoryItemDescription> accessItemFunc, Func<GrandHeistDescription> grandHeistDescriptionFunc) { }

	[CompilerGenerated]
	public long get_AccessGettingDuration() { }

	public InventoryItemDescription get_AccessItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_AccessItemFunc() { }

	[CompilerGenerated]
	public int get_AccessResetCopSalaryReward() { }

	[CompilerGenerated]
	public long get_AccessResetDuration() { }

	[CompilerGenerated]
	public long get_CastTime() { }

	public GrandHeistDescription get_GrandHeistDescription() { }

	[CompilerGenerated]
	public Func<GrandHeistDescription> get_GrandHeistDescriptionFunc() { }

}

