namespace Models.Models.RegionUserSettlement;

public class RegionUserSettlementModel
{
	private readonly IPrimitiveData<SectorDescription> _selfSector; //Field offset: 0x10
	private readonly IPrimitiveData<SettlementDescription> _selfSettlement; //Field offset: 0x18
	private readonly IPrimitiveData<PlotSlotDescription> _plotSlot; //Field offset: 0x20

	public bool HasAddress
	{
		 get { } //Length: 151
	}

	public PlotSlotDescription PlotSlot
	{
		 get { } //Length: 181
		 set { } //Length: 73
	}

	public SectorDescription SelfSector
	{
		 get { } //Length: 70
	}

	public SettlementDescription SelfSettlement
	{
		 get { } //Length: 70
	}

	public RegionUserSettlementModel(RegionUserCommonPartData commonPart) { }

	public bool get_HasAddress() { }

	public PlotSlotDescription get_PlotSlot() { }

	public SectorDescription get_SelfSector() { }

	public SettlementDescription get_SelfSettlement() { }

	public void set_PlotSlot(PlotSlotDescription value) { }

	public void SetAddress(SectorDescription sector, SettlementDescription settlement) { }

	public void UnsetAddress() { }

}

