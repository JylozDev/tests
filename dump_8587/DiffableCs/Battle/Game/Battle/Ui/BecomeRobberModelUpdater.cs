namespace Game.Battle.Ui;

public class BecomeRobberModelUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly InputHoldModel _inputHoldModel; //Field offset: 0x18
	private readonly InputAction _action; //Field offset: 0x20
	private readonly List<IScreenModel> _dialogs; //Field offset: 0x28
	private bool _canPressing; //Field offset: 0x30

	public BecomeRobberModelUpdater(BattleModel battleModel, GlobalModel globalModel, InputAction action, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	private void OnStarted(CallbackContext context) { }

	public override void Update() { }

}

