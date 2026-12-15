namespace Models.Data.Settlement;

public class SettlementPlotCommonPartData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OutbuildingSlotDescription, IPrimitiveData`1<OutbuildingDescription>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<OutbuildingDescription> <.ctor>b__0_0(OutbuildingSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SpotIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsLocked>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsReservedForMove>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <OwnerPublicId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <OwnerNickname>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <OwnerClanId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <OwnerClanName>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <OwnerClanTag>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<MainBuildingDescription> <MainBuildingSlot>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<CompoundWallDescription> <CompoundWallSlot>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData`1<OutbuildingDescription>> <OutbuildingSlots>k__BackingField; //Field offset: 0x70

	public IPrimitiveData<CompoundWallDescription> CompoundWallSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsLocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsReservedForMove
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<MainBuildingDescription> MainBuildingSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData`1<OutbuildingDescription>> OutbuildingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> OwnerClanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> OwnerClanName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> OwnerClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> OwnerNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> OwnerPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> SpotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementPlotCommonPartData() { }

	[CompilerGenerated]
	public IPrimitiveData<CompoundWallDescription> get_CompoundWallSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsLocked() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsReservedForMove() { }

	[CompilerGenerated]
	public IPrimitiveData<MainBuildingDescription> get_MainBuildingSlot() { }

	[CompilerGenerated]
	public ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData`1<OutbuildingDescription>> get_OutbuildingSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_OwnerClanId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_OwnerClanName() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_OwnerClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_OwnerNickname() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_OwnerPublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SpotIndex() { }

}

