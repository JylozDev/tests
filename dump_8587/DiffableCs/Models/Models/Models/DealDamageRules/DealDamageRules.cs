namespace Models.Models.DealDamageRules;

public static class DealDamageRules
{

	public static void NonLethalDamage(long now, int damage, HealthModel healthModel, RestoreHealthModel restoreHealthModel, PlayerRoleDescription roleDescription, out int healthDamage) { }

	public static void PureDamage(long now, int damage, HealthModel healthModel, KnockoutModel knockoutModel, RestoreHealthModel restoreHealthModel, PlayerRoleDescription roleDescription, ArrestTargetModel arrestTargetModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, out int healthDamage) { }

	public static void WeaponDamage(long now, int damage, ArmorModel armorModel, HealthModel healthModel, KnockoutModel knockoutModel, RestoreHealthModel restoreHealthModel, PlayerRoleDescription roleDescription, ArrestTargetModel arrestTargetModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, out int armorDamage, out int healthDamage) { }

}

