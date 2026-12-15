namespace Game.Battle.UiUpdater.InfoHints;

public class ChangeRoleInfoHintUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly InputHoldModel _becomeRobberInputModel; //Field offset: 0x18
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x20
	private PlayerRoleDescription _role; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30

	public ChangeRoleInfoHintUpdater(IBattleEntitiesModel battleEntitiesModel, InputHoldModel becomeRobberInputModel, GlobalModel globalModel) { }

	public override void Update() { }

}

