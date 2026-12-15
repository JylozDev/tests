namespace Game.Battle.Inventory.RestrictedCells;

public class EquipRestrictedShadowUpdater : UpdaterPoolItem, IUpdater
{
	private RestrictedCellsModel _restrictedCellsModel; //Field offset: 0x20
	private IEquipSlotModel _equipSlotModel; //Field offset: 0x28
	private PooledLoadedComponentContent<Transform> _restrictedShadowPool; //Field offset: 0x30
	private Transform _parent; //Field offset: 0x38
	private IDisposableContent<Transform> _restrictedShadowContent; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public EquipRestrictedShadowUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private void DisposeRestrictedShadow() { }

	private void GenerateRestrictedShadow() { }

	public EquipRestrictedShadowUpdater Init(RestrictedCellsModel restrictedCellsModel, IEquipSlotModel equipSlotModel, PooledLoadedComponentContent<Transform> restrictedShadowPool, Transform parent) { }

	protected virtual void OnUpdate() { }

}

