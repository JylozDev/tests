namespace Game.Battle.EntityModel.VehicleBench;

public class VehicleBenchKeyboardMouseInputHandler : UpdaterPoolItem, IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public VehicleBenchKeyboardMouseInputHandler() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleBenchKeyboardMouseInputHandler Init(GlobalModel globalModel, BattleModel battleModel, CurrentInventoryModel currentInventoryModel, IVehicleBenchSlotModel[] slots, Dictionary<IVehicleBenchSlotModel, IItemMoveContext> itemMoveContexts, InputActions inputActions, VehicleBenchDialogView dialogView, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

