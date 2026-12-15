namespace Game.Battle.DeathDialog;

public class DeathDialogGrayScreenUpdater : IUpdater
{
	private readonly DeathScreenView _view; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly DeathScreenModel _model; //Field offset: 0x20
	private long _lastTime; //Field offset: 0x28
	private long _startBlurTime; //Field offset: 0x30

	public DeathDialogGrayScreenUpdater(DeathScreenView view, IRegisterDisposable registerDisposable, BattleModel battleModel) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	private void LoadAndShow() { }

	public override void Update() { }

}

