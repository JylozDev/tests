namespace Game.Battle.EntityModel.Plot.Builder.Outbuilding;

internal class MethLaboratoryVfxUpdater : IUpdater
{
	private readonly PlotOutbuildingSlotModel _slotModel; //Field offset: 0x10
	private readonly PlotOutbuildingViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly Transform _parent; //Field offset: 0x20
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x28
	private IDisposableContent<ParticleSystem> _content; //Field offset: 0x30
	private CargoProductionWorkbenchRecipeDescription _description; //Field offset: 0x38
	private bool _isContentLoading; //Field offset: 0x40
	private bool _needDispose; //Field offset: 0x41

	public MethLaboratoryVfxUpdater(PlotOutbuildingSlotModel slotModel, PlotOutbuildingViewDescriptions viewDescriptions, MethLaboratoryView view, GlobalModel globalModel, IRegisterDisposable registerDisposable) { }

	private void Create(CargoProductionWorkbenchRecipeDescription description) { }

	private void Dispose() { }

	private bool IsContentLoaded(CargoProductionWorkbenchRecipeDescription description) { }

	private void TryAddToLoad(CargoProductionWorkbenchRecipeDescription description) { }

	public override void Update() { }

}

