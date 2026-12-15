namespace Game.Global.BattlePass;

public class BattlePassContentLoadingUpdater : IUpdater
{
	private readonly BattlePassContentLoadingModel _model; //Field offset: 0x10
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly BattlePassViewDescriptions _viewDescriptions; //Field offset: 0x28
	private bool _wasSet; //Field offset: 0x30
	private BattlePassViewDescription _target; //Field offset: 0x38
	private LoadedContentScope _pendingScope; //Field offset: 0x40
	private LoadedContentScope _loadedScope; //Field offset: 0x48

	public BattlePassContentLoadingUpdater(BattlePassContentLoadingModel model, ScopesLoadingModel scopesLoadingModel, INow now, BattlePassViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private void FinishLoading() { }

	private void StartLoading() { }

	private void UnloadLoaded() { }

	private void UnloadPending() { }

	public override void Update() { }

}

