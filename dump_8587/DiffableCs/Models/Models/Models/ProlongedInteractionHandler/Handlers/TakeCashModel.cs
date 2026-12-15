namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class TakeCashModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, IMoneyWorkbenchModel> _moneyWorkbenches; //Field offset: 0x10
	private readonly Dictionary<PlotSlotDescription, PlotModel> _slotPlotModels; //Field offset: 0x18
	private readonly Dictionary<Int32, PlotSlotDescription> _plotSlotByEntity; //Field offset: 0x20
	private readonly Dictionary<Int32, CargoExchangerModel> _cargoExchangers; //Field offset: 0x28
	private readonly Dictionary<Int32, SettlementCashModel> _settlementCashModels; //Field offset: 0x30
	private readonly Dictionary<Int32, CashLootNodeModel> _cashLootNodes; //Field offset: 0x38
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x40
	private readonly Dictionary<Int32, LocationCharacterLaunderingDescription> _characterLaunderers; //Field offset: 0x48
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x50

	public virtual MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 138
	}

	internal virtual UseEntityCommandDescription StartCommand
	{
		internal get { } //Length: 141
	}

	internal virtual UseEntityCommandDescription StopCommand
	{
		internal get { } //Length: 141
	}

	public TakeCashModel(Dictionary<Int32, IMoneyWorkbenchModel> moneyWorkbenches, Dictionary<PlotSlotDescription, PlotModel> slotPlotModels, Dictionary<Int32, PlotSlotDescription> plotSlotByEntity, Dictionary<Int32, CargoExchangerModel> cargoExchangers, Dictionary<Int32, SettlementCashModel> settlementCashModels, Dictionary<Int32, CashLootNodeModel> cashLootNodes, Dictionary<Int32, IInteractEntityModel> interactEntities, Dictionary<Int32, LocationCharacterLaunderingDescription> characterLaunderers, IWorldInterruptModel worldInterruptModel) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	private bool FinishTake(ProlongedInteractionModel prolongedInteractionModel, IInventoryModel inventoryModel, long now, CharacterLaunderingModel characterLaunderingModel, VipModel vipModel) { }

	private bool FinishTakeCargoExchanger(long now, CargoExchangerModel cargoExchangerModel, IInventoryModel inventoryModel, ProlongedInteractionModel prolongedInteractionModel) { }

	private bool FinishTakeCashLootNode(long now, CashLootNodeModel cashLootNodeModel, IInventoryModel inventoryModel, ProlongedInteractionModel prolongedInteractionModel) { }

	private bool FinishTakeCharacterLaundering(long now, CharacterLaunderingModel characterLaunderingModel, VipModel vipModel, IInventoryModel inventoryModel, ProlongedInteractionModel prolongedInteractionModel) { }

	private bool FinishTakeMoneyWorkbench(long now, IInventoryModel inventoryModel, IMoneyWorkbenchModel moneyWorkbenchModel, ProlongedInteractionModel prolongedInteractionModel) { }

	private bool FinishTakeSettlementCash(long now, SettlementCashModel settlementCashModel, IInventoryModel inventoryModel, ProlongedInteractionModel prolongedInteractionModel) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	private bool IsStop(long now, CharacterValidationModel validationModel, IPositionModel positionModel, CharacterLaunderingModel characterLaunderingModel, int entityId) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

