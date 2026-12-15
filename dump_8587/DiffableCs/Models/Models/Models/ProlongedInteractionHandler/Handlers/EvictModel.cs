namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class EvictModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, ArchitectTableModel> _architectTables; //Field offset: 0x10
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x18
	private readonly Dictionary<Int32, PlotSlotDescription> _plotSlotByEntity; //Field offset: 0x20
	private readonly Dictionary<PlotSlotDescription, PlotModel> _slotPlotModels; //Field offset: 0x28
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x30
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x38
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x40
	private readonly InventoryItemDescription _evictPriceItem; //Field offset: 0x48

	public virtual MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 141
	}

	internal virtual UseEntityCommandDescription StartCommand
	{
		internal get { } //Length: 141
	}

	internal virtual UseEntityCommandDescription StopCommand
	{
		internal get { } //Length: 141
	}

	public EvictModel(WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel, IWorldInterruptModel worldInterruptModel) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	private bool TryGetPlotModel(int entityId, out PlotModel plotModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

