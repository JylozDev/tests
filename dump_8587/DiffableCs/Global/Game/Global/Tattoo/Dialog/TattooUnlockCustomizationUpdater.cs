namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockCustomizationUpdater : IUpdater
{
	private readonly TattooUnlockDialogModel _dialogModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly CharacterCustomizationModel _customizationModel; //Field offset: 0x20
	private readonly TattooUnlockCustomizationModel _customizationTempModel; //Field offset: 0x28
	private readonly List<IUpdater> _updaters; //Field offset: 0x30
	private TattooUnlockDialogState _lastState; //Field offset: 0x38

	public TattooUnlockCustomizationUpdater(TattooUnlockDialogModel dialogModel, GlobalScreenContent globalScreenContent, TattooUnlockSceneView tattooUnlockSceneView, SkinCenterModel skinCenterModel, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable disposable) { }

	public override void Update() { }

	private void UpdateCustomization() { }

}

