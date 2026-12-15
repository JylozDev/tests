namespace Game.Battle.Inventory.RestrictedCells;

public class PocketRestrictedShadowUpdater : UpdaterPoolItem, IUpdater
{
	private RestrictedCellsModel _restrictedCellsModel; //Field offset: 0x20
	private IPocketSlotModel _pocketSlotModel; //Field offset: 0x28
	private Transform _parent; //Field offset: 0x30
	private PooledLoadedComponentContent<Transform> _restrictedShadowPool; //Field offset: 0x38
	private IDisposableContent<Transform> _restrictedShadowContent; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public PocketRestrictedShadowUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private void DisposeRestrictedShadow() { }

	private void GenerateRestrictedShadow() { }

	public PocketRestrictedShadowUpdater Init(RestrictedCellsModel restrictedCellsModel, IPocketSlotModel pocketSlotModel, Transform parent, PooledLoadedComponentContent<Transform> restrictedShadowPool) { }

	protected virtual void OnUpdate() { }

}

