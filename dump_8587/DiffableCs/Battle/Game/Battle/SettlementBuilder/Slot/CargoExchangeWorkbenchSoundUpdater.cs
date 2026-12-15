namespace Game.Battle.SettlementBuilder.Slot;

public class CargoExchangeWorkbenchSoundUpdater : IUpdater
{
	private readonly CargoExchangeWorkbenchModel _model; //Field offset: 0x10
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly CargoExchangeWorkbenchViewDescriptions _workbenchViewDescriptions; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private bool _anyWorking; //Field offset: 0x30

	public CargoExchangeWorkbenchSoundUpdater(CargoExchangeWorkbenchModel model, GameObject soundEmitter, CargoExchangeWorkbenchViewDescriptions workbenchViewDescriptions, INow now, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

