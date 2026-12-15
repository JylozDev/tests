namespace Models.Utils.InputRules;

public static class ChangeImmunityRules
{

	public static bool CanInputAffectImmunity(long now, CharacterImmuneStateModel immuneModel, BattleCharacterHoldingCellModel holdingCellModel) { }

	public static void RemoveImmunityDueToAttack(CharacterImmuneStateModel immuneModel, BattleCharacterHoldingCellModel holdingCellModel) { }

	public static void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	public static void UpdateImmunityDueToInput(long now, CharacterImmuneStateModel immuneModel, BattleCharacterHoldingCellModel holdingCellModel) { }

}

