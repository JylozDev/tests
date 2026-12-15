namespace Game.Battle.Entities.BattleCharacter.Stats.Updaters;

public class CharacterOverlayModelUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly HideObjectViewDescriptions _hideObjectViewDescriptions; //Field offset: 0x20
	private readonly LocalizedString _unknownNickname; //Field offset: 0x28

	public CharacterOverlayModelUpdater(GlobalModel globalModel, BattleModel battleModel, HideObjectViewDescriptions hideObjectViewDescriptions, HudLocalization hudLocalization, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	private Vector3 GetOverlayPosition(IPositionModel positionModel, PhysicsCharacterConfig physicsCharacter, CharacterStatus status, bool isKnockedOut, float crouch, bool isInVehicle) { }

	private static InVehicleModel GetWarpInVehicleModel(BattleCharacterEntityModel characterEntityModel) { }

	private void OnSelectedLocaleChanged(Locale locale) { }

	public override void Update() { }

	private void UpdatePositionAndStatus(BattleCharacterSlotModel slotModel, CharacterOverlayModel model) { }

	private void UpdatePositionAndStatusFromEntity(CharacterOverlayModel model, CharacterClientModel clientModel, BattleCharacterModel battleCharacterModel, InVehicleModel warpInVehicleModel) { }

	private void UpdatePositionAndStatusFromPartyMember(CharacterOverlayModel model, IMemberBattleDataModel characterInfo, PartyMemberModel partyMemberModel, IEntityModel entityModel) { }

	private void UpdateUserType(BattleCharacterSlotModel slotModel, CharacterOverlayModel model) { }

}

