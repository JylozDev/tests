namespace Game.Battle.ClanBattle.Conquest;

public class ClanBattleConquestObjectTargetProvider : TargetProvider
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly ClanBattleConquestObjectTargetActions _targetActions; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30

	public ClanBattleConquestObjectTargetProvider(IBattleEntitiesModel battleEntitiesModel, ClanBattleConquestObjectTargetActions targetActions, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

