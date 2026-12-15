namespace Game.Battle.Entities.BattleCharacter.Stats;

public static class CharacterStatusRules
{
	private const float _yOffset = 0,1; //Field offset: 0x0
	private const float _yOffsetInVehicle = -0,5; //Field offset: 0x0

	public static CharacterStatus GetCharacterStatus(BattleCharacterModel model, out long endTs) { }

	public static long GetCharacterStatusDuration(CharacterStatus status) { }

	public static CharacterStatus GetPartyMemberStatus(IMemberBattleDataModel characterInfo, bool hasBribeOffer, out long endTs) { }

	public static float GetStatusOffset(CharacterStatus status, bool isKnockedOut, PhysicsCharacterConfig physicsCharacter, float crouch, bool isInVehicle) { }

	private static bool IsReviveEndsFirst(long reviveEndTs, bool isHandcuff, bool isArresting, long arrestEndTs) { }

	public static void UpdateStatus(CharacterOverlayStatView view, CharacterStatus status, long duration, long endTs, INow now) { }

}

