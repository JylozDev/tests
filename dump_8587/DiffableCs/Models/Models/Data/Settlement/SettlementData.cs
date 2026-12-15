namespace Models.Data.Settlement;

public class SettlementData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlotSlotDescription, PlotSlotData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal PlotSlotData <.ctor>b__0_0(PlotSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly SettlementCommonPartData <CommonPartData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<PlotSlotDescription, PlotSlotData> <Slots>k__BackingField; //Field offset: 0x28

	public SettlementCommonPartData CommonPartData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<PlotSlotDescription, PlotSlotData> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementData() { }

	[CompilerGenerated]
	public SettlementCommonPartData get_CommonPartData() { }

	[CompilerGenerated]
	public ReferenceMapData<PlotSlotDescription, PlotSlotData> get_Slots() { }

}

