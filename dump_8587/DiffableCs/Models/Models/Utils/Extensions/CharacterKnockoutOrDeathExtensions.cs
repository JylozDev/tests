namespace Models.Utils.Extensions;

[Extension]
public static class CharacterKnockoutOrDeathExtensions
{

	public static CharacterKnockoutOrDeathRobberStateDescription GetRobberState(long now, SurrenderModel targetSurrenderModel, ArrestTargetModel targetArrestModel, KnockoutModel targetKnockoutModel) { }

	[Extension]
	public static void Revive(BattleCharacterModel characterModel, long now) { }

}

