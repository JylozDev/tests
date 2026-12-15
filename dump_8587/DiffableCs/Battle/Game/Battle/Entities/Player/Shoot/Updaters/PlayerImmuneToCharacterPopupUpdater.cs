namespace Game.Battle.Entities.Player.Shoot.Updaters;

public class PlayerImmuneToCharacterPopupUpdater : IUpdater
{
	private const long _delayImmuneShow = 500; //Field offset: 0x0
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x10
	private readonly ClientImmunePopupModel _immuneModel; //Field offset: 0x18
	private readonly PopupDamageModel _popupDamageModel; //Field offset: 0x20
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly PartyModel _partyModel; //Field offset: 0x38
	private readonly ClanBattleTeamsCacheModel _clanModel; //Field offset: 0x40
	private readonly ClientCharacterSlotsModel _slotsModel; //Field offset: 0x48
	private readonly Dictionary<BattleCharacterModel, Int64> _delayShowImmunePopups; //Field offset: 0x50
	private readonly HashSet<BattleCharacterModel> _removed; //Field offset: 0x58

	public PlayerImmuneToCharacterPopupUpdater(PlayerEntityModel playerEntityModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenView battleScreenView) { }

	private bool CanSetDamage(BattleCharacterModel target, DamageType type) { }

	public override void Update() { }

}

