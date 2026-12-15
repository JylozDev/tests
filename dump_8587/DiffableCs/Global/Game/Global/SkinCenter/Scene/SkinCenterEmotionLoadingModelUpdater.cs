namespace Game.Global.SkinCenter.Scene;

public class SkinCenterEmotionLoadingModelUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly EmotionViewDescriptions _emotionViewDescriptions; //Field offset: 0x20
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x28
	private readonly SkinLoadingModel<String> _loadingModel; //Field offset: 0x30
	private readonly HashSet<ILoadedContentScope> _loadedScopes; //Field offset: 0x38
	private ILoadedContentScope _lastScope; //Field offset: 0x40
	private int _lastVersion; //Field offset: 0x48
	private CharacterSexDescription _lastPreviewSex; //Field offset: 0x50

	public SkinCenterEmotionLoadingModelUpdater(SkinCenterDialogModel dialogModel, EmotionViewDescriptions emotionViewDescriptions, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	private void LoadContent() { }

	public override void Update() { }

	private void UpdateByPackPreview() { }

}

