namespace Models.Data.Settlement;

public class PlotSlotData : CompositeData
{
	[CompilerGenerated]
	private readonly SettlementPlotCommonPartData <CommonPartData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SettlementPlotClientPartData <ClientPartData>k__BackingField; //Field offset: 0x28

	public SettlementPlotClientPartData ClientPartData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementPlotCommonPartData CommonPartData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotSlotData() { }

	[CompilerGenerated]
	public SettlementPlotClientPartData get_ClientPartData() { }

	[CompilerGenerated]
	public SettlementPlotCommonPartData get_CommonPartData() { }

}

