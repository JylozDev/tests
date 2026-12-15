namespace Game.Battle.EntityModel.VehicleBench;

public class VehicleBuilderGlowViewUpdater : UpdaterPoolItem, IUpdater
{
	private VehicleBenchDialogView _view; //Field offset: 0x20
	private IVehicleBenchSlotModel[] _slots; //Field offset: 0x28
	private BattleModel _battleModel; //Field offset: 0x30
	private PlotModel _plotModel; //Field offset: 0x38
	private Func<Boolean> _isDragSuitableItem; //Field offset: 0x40

	public VehicleBuilderGlowViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleBuilderGlowViewUpdater Init(VehicleBenchDialogView view, IVehicleBenchSlotModel[] slots, BattleModel battleModel, PlotModel plotModel, Func<Boolean> isDragSuitableItemSuitableItem) { }

	protected virtual void OnUpdate() { }

}

