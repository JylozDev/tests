namespace Game.Battle.Entities.Shelving;

public class ShelvingCargoSlotViewUpdater : IUpdater
{
	private readonly CargoInventorySlotModel _slot; //Field offset: 0x10
	private readonly CargoViewDescriptions _cargoViewDescriptions; //Field offset: 0x18
	private readonly Vector3 _localPosition; //Field offset: 0x20
	private readonly Quaternion _localRotation; //Field offset: 0x2C
	private readonly Transform _parent; //Field offset: 0x40
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x48
	private IDisposableContent<CargoView> _cargoOnShelving; //Field offset: 0x50
	private CargoDescription _cargo; //Field offset: 0x58
	private CargoViewDescription _cargoViewDescription; //Field offset: 0x60
	private bool _isInitialized; //Field offset: 0x68

	public ShelvingCargoSlotViewUpdater(ScopesLoadingModel scopesLoadingModel, CargoInventorySlotModel slot, CargoViewDescriptions cargoViewDescriptions, Vector3 localPosition, Quaternion localRotation, Transform parent, IRegisterDisposable registerDisposable) { }

	private void ClearCargo() { }

	private void CreateCargo() { }

	private void Dispose() { }

	public override void Update() { }

}

