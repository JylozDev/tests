namespace Models.Utils.Extensions;

public static class ShotExtensions
{

	public static long GetShotStartTs(long shotEndTs, WeaponDescription weapon) { }

	public static long GetShotStartTs(FireModel fireModel, ShotArgsModel shotArgsModel) { }

	public static bool ValidateCharacterState(SprintModel sprintModel, QuickSlotSelectProgressModel quickSlotSelectProgressModel, CharacterCargoModel cargoModel, BreakColliderModel breakColliderModel, MeleeAttackModel meleeAttackModel, BecomeRobberModel becomeRobberModel, ItemActionProcessModel itemActionProcessModel, CharacterValidationModel characterValidationModel, KnockoutModel knockoutModel, bool isWeaponBroken) { }

	public static bool ValidateShotInputTimeOffset(long now, long tickPeriod, bool isFirstShotInQueue, long shotPlayerTimeOffset, long shotEndTs) { }

}

