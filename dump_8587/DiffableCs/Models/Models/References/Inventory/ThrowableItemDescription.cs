namespace Models.References.Inventory;

[BinarySerializable]
public class ThrowableItemDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<ThrowableItemTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <TakeInTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <CastTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <PostCastTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<GrenadeDescription> <GrenadeFunc>k__BackingField; //Field offset: 0x40

	public long CastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeDescription Grenade
	{
		 get { } //Length: 37
	}

	public Func<GrenadeDescription> GrenadeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsGrenade
	{
		 get { } //Length: 49
	}

	public long PostCastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long TakeInTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ThrowableItemTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<ThrowableItemTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ThrowableItemDescription(string id, int index, Func<ThrowableItemTypeDescription> typeFunc, long takeInTime, long castTime, long postCastTime, Func<GrenadeDescription> grenadeFunc) { }

	[CompilerGenerated]
	public long get_CastTime() { }

	public GrenadeDescription get_Grenade() { }

	[CompilerGenerated]
	public Func<GrenadeDescription> get_GrenadeFunc() { }

	public bool get_IsGrenade() { }

	[CompilerGenerated]
	public long get_PostCastTime() { }

	[CompilerGenerated]
	public long get_TakeInTime() { }

	public ThrowableItemTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<ThrowableItemTypeDescription> get_TypeFunc() { }

}

