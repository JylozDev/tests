namespace Game.Global.SkinCenter.Customization;

public class CachedCharacterCustomizationLoadingModelUpdater : IUpdater
{
	private readonly CharacterCustomizationModel _characterCustomizationModel; //Field offset: 0x10
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x18
	private readonly ICustomizationVersionModel _versionModel; //Field offset: 0x20
	private readonly ISkinLoadingModel<ICustomizationSnapshotModel> _loadingModel; //Field offset: 0x28
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x30
	private readonly HashSet<ILoadedContent> _loadedContents; //Field offset: 0x38
	private readonly List<LoadedContentScope> _finishedScopes; //Field offset: 0x40
	private LoadedContentScope _loadingScope; //Field offset: 0x48
	private TaskCompletionSource<Boolean> _loadingCompletionSource; //Field offset: 0x50

	public CachedCharacterCustomizationLoadingModelUpdater(CharacterCustomizationModel characterCustomizationModel, ICustomizationModel customizationModel, ICustomizationVersionModel versionModel, ISkinLoadingModel<ICustomizationSnapshotModel> loadingModel, ScopesLoadingModel scopesLoadingModel, HashSet<ILoadedContent> loadedContents, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	private void CancelLoading() { }

	private void FinishLoading() { }

	private void StartLoading() { }

	public override void Update() { }

}

