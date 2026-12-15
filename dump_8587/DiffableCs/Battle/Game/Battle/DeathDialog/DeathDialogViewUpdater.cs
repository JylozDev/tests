namespace Game.Battle.DeathDialog;

public class DeathDialogViewUpdater : IUpdater
{
	private readonly DeathScreenView _view; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly BlackListModel _blackListModel; //Field offset: 0x28
	private readonly DeathScreenModel _model; //Field offset: 0x30
	private readonly LocalizedString[] _buttonTitles; //Field offset: 0x38

	public DeathDialogViewUpdater(DeathScreenView view, BattleModel battleModel, BlackListModel blackListModel) { }

	public override void Update() { }

}

