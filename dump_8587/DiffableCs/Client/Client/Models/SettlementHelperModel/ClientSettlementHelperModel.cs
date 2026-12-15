namespace Client.Models.SettlementHelperModel;

public class ClientSettlementHelperModel : ISettlementHelperModel
{
	private readonly SettlementModel _settlementModel; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x20
	private readonly ISettlementOwnershipModel _settlementOwnershipModel; //Field offset: 0x28

	public ClientSettlementHelperModel(SettlementModel settlementModel, WorldEntitiesModel worldEntitiesModel, ICharacterSlotsModel characterSlotsModel, ISettlementOwnershipModel settlementOwnershipModel) { }

	public override bool HaveAccessEntity(int entityId, long publicId) { }

	public override bool IsCentralSectorHasOwner() { }

	public override bool IsOwnerByEntityId(PlotSlotDescription plotSlotDescription, int characterEntityId) { }

	public override bool IsSectorHasOwner() { }

	public override bool IsSettlementHasOwner() { }

	public override bool IsSettlementOwner(int characterEntityId) { }

	public override bool IsSettlementOwner(long publicId) { }

	public override bool IsSettlementOwnerOrPlotOwner(int characterEntityId) { }

	public override bool IsSettlementOwnerOrPlotOwner(long publicId) { }

	public override bool IsSettlementPlotOwner(long publicId) { }

}

