namespace Game.Battle.Observer;

public class BattleObserverUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public InputHandlersManager inputs; //Field offset: 0x10
		public BattleObserverInputHandler handler; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IUpdater _updaters; //Field offset: 0x10

	public BattleObserverUpdater(Transform hudContainer, BattleUiNoScaleView noScaleView, BattleScreenView battleScreenView, IRoomConnection roomConnectionsBattle, InputHandlersManager inputs, ObserverActions inputActions, ObserverInputModel observerModel, CursorLockModel cursorLockModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

