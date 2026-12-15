namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

internal class CargoProductionWorkbenchSoundUpdater : IUpdater
{
	private readonly CargoProductionWorkbenchModel _model; //Field offset: 0x10
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly CargoProductionWorkbenchViewDescriptions _viewDescriptions; //Field offset: 0x20
	private bool _isWorking; //Field offset: 0x28

	public CargoProductionWorkbenchSoundUpdater(CargoProductionWorkbenchModel model, GameObject soundEmitter, CargoProductionWorkbenchViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

