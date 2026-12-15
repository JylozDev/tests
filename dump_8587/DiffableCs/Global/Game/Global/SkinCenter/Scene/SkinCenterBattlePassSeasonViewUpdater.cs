namespace Game.Global.SkinCenter.Scene;

public class SkinCenterBattlePassSeasonViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly BattlePassContentLoadingModel _contentLoadingModel; //Field offset: 0x18
	private readonly Transform _container; //Field offset: 0x20
	private BattlePassViewDescription _generated; //Field offset: 0x28
	private IDisposableContent<Transform> _disposableContent; //Field offset: 0x30

	public SkinCenterBattlePassSeasonViewUpdater(SkinCenterDialogModel dialogModel, BattlePassContentLoadingModel contentLoadingModel, Transform container, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

