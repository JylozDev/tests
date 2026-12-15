namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterCargoViewUpdater : LODUpdater
{
	private readonly CharacterCargoModel _cargoModel; //Field offset: 0x18
	private readonly Transform _parentRight; //Field offset: 0x20
	private readonly Transform _parentLeft; //Field offset: 0x28
	private readonly CargoViewDescriptions _cargoViewDescriptions; //Field offset: 0x30
	private readonly CompositeSharedMaterialsProvider _materialsProvider; //Field offset: 0x38
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x40
	private CargoDescription _oldCargo; //Field offset: 0x48
	private IDisposableContent<CargoHandView> _viewRight; //Field offset: 0x50
	private IDisposableContent<CargoHandView> _viewLeft; //Field offset: 0x58
	private CargoViewDescription _cargoViewDescription; //Field offset: 0x60
	private bool _isInitialized; //Field offset: 0x68

	public CharacterCargoViewUpdater(CharacterCargoModel cargoModel, Transform parentRight, Transform parentLeft, IRegisterDisposable registerDisposable, ScopesLoadingModel scopesLoadingModel, CargoViewDescriptions cargoViewDescriptions, CompositeSharedMaterialsProvider materialsProvider) { }

	private void CreateCargo() { }

	private void Dispose() { }

	private void DisposeCargoView(ref IDisposableContent<CargoHandView>& cargoView) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void SetupCargoView(ref IDisposableContent<CargoHandView>& cargo, Transform parent, IComponentInstantiateContent<CargoHandView> template) { }

}

