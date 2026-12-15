namespace Models.Data.Settlement;

public class SettlementPlotClientPartData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OutbuildingSlotDescription, PlotOutbuildingSlotClientData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal PlotOutbuildingSlotClientData <.ctor>b__0_0(OutbuildingSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <LockedSpotIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsPlotUnderConstruction>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsBlockingColliderActive>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<OutbuildingSlotDescription, PlotOutbuildingSlotClientData> <OutbuildingSlots>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Boolean> IsBlockingColliderActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsPlotUnderConstruction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> LockedSpotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<OutbuildingSlotDescription, PlotOutbuildingSlotClientData> OutbuildingSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementPlotClientPartData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsBlockingColliderActive() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsPlotUnderConstruction() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_LockedSpotIndex() { }

	[CompilerGenerated]
	public ReferenceMapData<OutbuildingSlotDescription, PlotOutbuildingSlotClientData> get_OutbuildingSlots() { }

}

