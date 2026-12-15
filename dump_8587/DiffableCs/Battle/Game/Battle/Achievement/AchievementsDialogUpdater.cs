namespace Game.Battle.Achievement;

public class AchievementsDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public IInputHandler inputHandler; //Field offset: 0x20
		public IDisposableContent<AchievementsDialogView> content; //Field offset: 0x28

		public <>c__DisplayClass7_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly AchievementsDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x18
	private readonly ReputationDialogModel _reputationDialogModel; //Field offset: 0x20
	private readonly BattleCharacterModel _playerModel; //Field offset: 0x28
	private readonly AchievementsDialogView _view; //Field offset: 0x30
	private readonly IUpdater[] _updaters; //Field offset: 0x38
	private bool _isCovered; //Field offset: 0x40

	public AchievementsDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, Transform parent, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private static UISoundEventView[] GetStickerSoundViews(AchievementSticker[] stickers) { }

	private bool IsReturnBlocked() { }

	public override void Update() { }

	private void UpdateCovered() { }

}

