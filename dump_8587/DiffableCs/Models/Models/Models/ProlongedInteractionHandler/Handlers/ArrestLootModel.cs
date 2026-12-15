namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class ArrestLootModel : CommonProlongedInteractionHandlerModel
{
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x10
	private readonly Dictionary<Int32, CargoExchangerModel> _cargoExchangers; //Field offset: 0x18
	private readonly Dictionary<Int32, CashLootNodeModel> _cashLootNodes; //Field offset: 0x20
	private readonly Dictionary<Int32, ILootModel> _loots; //Field offset: 0x28
	private readonly Dictionary<Int32, CargoModel> _cargos; //Field offset: 0x30
	private readonly Dictionary<Int32, IVehicleLootModel> _vehicleLoots; //Field offset: 0x38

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

	public ArrestLootModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel) { }

	private bool CheckArrest(int entityId, out long time) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

