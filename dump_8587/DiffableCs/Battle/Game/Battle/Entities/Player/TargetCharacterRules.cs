namespace Game.Battle.Entities.Player;

public static class TargetCharacterRules
{
	public const float RaycastOffset = 0,001; //Field offset: 0x0
	public static readonly int DefaultMask; //Field offset: 0x0
	public static readonly int Mask; //Field offset: 0x4

	private static TargetCharacterRules() { }

	public static float GetOverlayDistance(IsHiddenModel hiddenModel, IWeaponModel weaponModel, AimingModel aimingModel, WeaponViewDescriptions weaponViewDescriptions) { }

	public static float GetTargetDistance(IsHiddenModel hiddenModel, IWeaponModel weaponModel, WeaponViewDescriptions weaponViewDescriptions) { }

}

