namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterTargetProvider : TargetActionsProvider
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x20
	private readonly BattleCharacterTargetActions _actions; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private readonly BattleModeDescription _battleMode; //Field offset: 0x48
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x50
	private readonly BattleCharacterSlotModel _battleCharacterSlotModel; //Field offset: 0x58
	private ValueTuple<ITargetAction, UnityRaycastTargetOptions> _cachedAction; //Field offset: 0x60

	public BattleCharacterTargetProvider(BattleCharacterEntityModel character, BattleCharacterTargetActions actions, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, UnavailableTargetActionsKeys unavailableKeys, BattleModeDescription battleMode, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, BattleCharacterSlotModel battleCharacterSlotModel) { }

	protected private virtual void FillTargetActions(List<ITargetAction> actions) { }

}

