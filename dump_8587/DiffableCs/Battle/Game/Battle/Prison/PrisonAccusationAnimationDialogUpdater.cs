namespace Game.Battle.Prison;

public class PrisonAccusationAnimationDialogUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GameObject _uiEventObject; //Field offset: 0x18
	private readonly PrisonAccusationDialogModel _dialogModel; //Field offset: 0x20
	private readonly PrisonAccusationView _dialogView; //Field offset: 0x28
	private AccusationStep _lastStep; //Field offset: 0x30
	private bool _wasAccusationTweenStarted; //Field offset: 0x34
	private readonly LoadingModel _loadingModel; //Field offset: 0x38
	private readonly PrisonSoundViewDescription _prisonSoundViewDescription; //Field offset: 0x40

	public PrisonAccusationAnimationDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, GameObject uiEventObject, PrisonAccusationDialogModel dialogModel, PrisonAccusationView dialogView, RegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

}

