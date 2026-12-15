namespace Game.Global.SkinCenter.Customization;

public class CharacterCustomizationLoadingModelUpdater : IUpdater
{
	private readonly CharacterCustomizationModel _characterCustomizationModel; //Field offset: 0x10
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x18
	private readonly ICustomizationVersionModel _versionModel; //Field offset: 0x20
	private readonly ISkinLoadingModel<ICustomizationSnapshotModel> _loadingModel; //Field offset: 0x28
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x30
	private ILoadedContentScope _loadedScope; //Field offset: 0x38
	private ILoadedContentScope _pendingScope; //Field offset: 0x40
	private TaskCompletionSource<Boolean> _pendingCompletion; //Field offset: 0x48

	public CharacterCustomizationLoadingModelUpdater(CharacterCustomizationModel characterCustomizationModel, ICustomizationModel customizationModel, ICustomizationVersionModel versionModel, ISkinLoadingModel<ICustomizationSnapshotModel> loadingModel, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

}

