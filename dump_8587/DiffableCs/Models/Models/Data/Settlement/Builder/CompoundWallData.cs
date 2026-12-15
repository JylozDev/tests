namespace Models.Data.Settlement.Builder;

public class CompoundWallData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public DatabaseCompoundWallData data; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal BuilderDoorData <.ctor>b__0(CompoundWallDoorSlotDescription doorSlotDescription) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsBlockingColliderActive>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<CompoundWallDoorSlotDescription, BuilderDoorData> <Doors>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TimestampData <RaidLockTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly BoolData <IsRaided>k__BackingField; //Field offset: 0x38

	public ReferenceMapData<CompoundWallDoorSlotDescription, BuilderDoorData> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsBlockingColliderActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BoolData IsRaided
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimestampData RaidLockTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CompoundWallData(DatabaseCompoundWallData data) { }

	[CompilerGenerated]
	public ReferenceMapData<CompoundWallDoorSlotDescription, BuilderDoorData> get_Doors() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsBlockingColliderActive() { }

	[CompilerGenerated]
	public BoolData get_IsRaided() { }

	[CompilerGenerated]
	public TimestampData get_RaidLockTs() { }

}

