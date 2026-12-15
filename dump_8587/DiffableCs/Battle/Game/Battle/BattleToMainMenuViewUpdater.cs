namespace Game.Battle;

public class BattleToMainMenuViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public BattleToMainMenuViewUpdater <>4__this; //Field offset: 0x10
		public IDisposableContent<DeferredAlarmView> disposableContent; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly DeferredAlarmView _view; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly GameObject _soundEmitter; //Field offset: 0x30
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x38
	private readonly Event _mainMenuTransitionSound; //Field offset: 0x40
	private bool _wasActive; //Field offset: 0x48

	public BattleToMainMenuViewUpdater(BattleScreenContent content, Transform topDialogParent, IBattleEntitiesModel battleEntitiesModel, INow now, PersonalNotificationModel personalNotificationModel, GameObject soundEmitter, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

