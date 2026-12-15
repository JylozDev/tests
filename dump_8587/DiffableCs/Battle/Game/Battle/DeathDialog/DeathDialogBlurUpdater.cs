namespace Game.Battle.DeathDialog;

public class DeathDialogBlurUpdater : IUpdater
{
	private readonly DeathScreenView _view; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly DeathScreenModel _model; //Field offset: 0x20
	private long _startBlurTime; //Field offset: 0x28

	public DeathDialogBlurUpdater(DeathScreenView view, BattleModel battleModel) { }

	public override void Update() { }

}

