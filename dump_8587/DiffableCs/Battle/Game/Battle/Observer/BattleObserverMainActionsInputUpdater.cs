namespace Game.Battle.Observer;

public class BattleObserverMainActionsInputUpdater : IUpdater
{
	private readonly ObserverActions _inputActions; //Field offset: 0x10
	private readonly ObserverInputModel _observerModel; //Field offset: 0x18
	private readonly CursorLockModel _cursorLockModel; //Field offset: 0x20
	private bool _hasLock; //Field offset: 0x28

	public BattleObserverMainActionsInputUpdater(ObserverActions inputActions, ObserverInputModel observerModel, CursorLockModel cursorLockModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	public override void Update() { }

}

