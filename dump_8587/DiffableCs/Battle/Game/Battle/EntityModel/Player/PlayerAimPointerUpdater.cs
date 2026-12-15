namespace Game.Battle.EntityModel.Player;

public class PlayerAimPointerUpdater : IUpdater
{
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10
	private readonly AimPointerView _view; //Field offset: 0x18
	private readonly SelectedQuickSlotModel _selectedQuickSlot; //Field offset: 0x20
	private readonly QuickSlotSelectProgressModel _quickSlotSelectProgress; //Field offset: 0x28
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x30
	private readonly PlayerClientModel _playerClientModel; //Field offset: 0x38
	private readonly IEquipSlotsModel _equipSlots; //Field offset: 0x40
	private readonly AimTargetModel _aimTargetModel; //Field offset: 0x48
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x50
	private readonly PartyModel _partyModel; //Field offset: 0x58
	private readonly ClanModel _clanModel; //Field offset: 0x60
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x68
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x70
	private readonly SprintModel _sprint; //Field offset: 0x78
	private readonly WeaponReloadModel _weaponReloadModel; //Field offset: 0x80
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0x88
	private readonly BlindedStateModel _blindedStateModel; //Field offset: 0x90
	private readonly EmotionModel _emotionModel; //Field offset: 0x98
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0xA0
	private readonly ClientCharacterSlotsModel _characterSlotsModel; //Field offset: 0xA8
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0xB0
	private readonly ScreenOpenChecker _checker; //Field offset: 0xB8
	private readonly InBattleSettingsModel _inBattleSettingsModel; //Field offset: 0xC0
	private readonly CharacterAimingModel _characterAimingModel; //Field offset: 0xC8
	private readonly PlayerFakeSpreadModel _playerFakeSpreadModel; //Field offset: 0xD0
	private readonly IntroCinematicModel _introCinematicModel; //Field offset: 0xD8
	private AimType _aimType; //Field offset: 0xE0

	public PlayerAimPointerUpdater(BattleModel battleModel, AimPointerView aimPointerView, WeaponViewDescriptions weaponViewDescriptions, PlayerClientModel playerClientModel, BattleCharacterModel serverModel, IBattleEntitiesModel battleEntitiesModel, GlobalModel globalModel) { }

	private DangerousLevel GetAimTargetDangerousLevel() { }

	private WeaponDescription GetSelectedWeapon() { }

	private void SetDispersion(float aim, WeaponSpreadViewDescription spreadDescription) { }

	public override void Update() { }

}

