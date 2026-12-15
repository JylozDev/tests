namespace Game.Battle.Entities.BattleCharacter.Stats.Updaters;

public class CharacterOverlayVisibleModelUpdater : IUpdater
{
	private const float _nicknameFromAlpha = 1; //Field offset: 0x0
	private const float _nicknameToAlpha = 0,5; //Field offset: 0x0
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly CharacterInVehiclesModel _charactersInVehiclesModel; //Field offset: 0x20
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x28
	private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel; //Field offset: 0x30
	private readonly OverlayModel _overlayModel; //Field offset: 0x38
	private readonly AimTargetModel _aimTargetModel; //Field offset: 0x40
	private readonly BattleSettingsDescription _battleSettingsDescription; //Field offset: 0x48
	private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel; //Field offset: 0x50
	private readonly CinemachineBrain _cinemachineBrain; //Field offset: 0x58
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x60
	private readonly CharacterRoleViewDescriptions _characterRoleViewDescriptions; //Field offset: 0x68
	private readonly ClanModel _clanModel; //Field offset: 0x70

	public CharacterOverlayVisibleModelUpdater(BattleModel battleModel, IRegisterDisposable registerDisposable, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, CinemachineBrain cinemachineBrain, WeaponViewDescriptions weaponViewDescriptions, CharacterRoleViewDescriptions characterRoleViewDescriptions, ClanModel clanModel) { }

	[CompilerGenerated]
	private void <.ctor>b__15_0() { }

	private bool CanShowStatusByKnockout(PlayerRoleDescription playerRole, PlayerRoleDescription targetRole, BattleCharacterSlotDescription targetSlot) { }

	private bool GetOverlayIsVisible(CharacterOverlayModel overlayModel, BattleCharacterModel player, BattleCharacterEntityModel characterEntityModel, VoiceChatRoomParticipantModel voiceChatParticipantModel) { }

	private bool IsClanBattleAlly(PlayerRoleDescription playerRole, BattleCharacterSlotDescription slot) { }

	private bool IsClanMemberIndicatorVisible(CharacterOverlayModel overlayModel, BattleCharacterEntityModel characterEntityModel) { }

	private bool IsHiddenFromPlayer(BattleCharacterEntityModel character) { }

	private bool IsInAimTarget(int characterId) { }

	private bool IsReachableByRaycast(BattleCharacterModel playerServerModel, BattleCharacterEntityModel characterEntityModel) { }

	private bool IsVisibleThroughWall(BattleCharacterEntityModel battleCharacterEntityModel, PlayerRoleDescription playerRole) { }

	private bool OverlayIsVisibleByStatus(CharacterStatus status, PlayerRoleDescription playerRole, PlayerRoleDescription targetRole, BattleCharacterSlotDescription targetSlot) { }

	public override void Update() { }

	private void UpdateDistanceVisibility(CharacterOverlayModel overlayModel, BattleCharacterModel player, BattleCharacterModel battleCharacterModel) { }

	private void UpdateOverlayModel(CharacterOverlayModel overlayModel, BattleCharacterSlotModel item) { }

}

