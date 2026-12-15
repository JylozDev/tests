namespace Models.Models.WeaponAimModeModel;

public static class WeaponAimModeModel
{

	public static AimModeDescription GetAimMode(IPrimitiveModel<AimModeDescription> aimModeModel, WeaponDescription weapon) { }

	public static WeaponAimModeDescription GetMode(IPrimitiveModel<AimModeDescription> aimModeModel, WeaponDescription weapon) { }

	public static bool ShouldUseLeftShoulderForCamera(IPrimitiveModel<AimModeDescription> aimModeModel, WeaponDescription weapon, AimingModel aimingModel, IPrimitiveModel<Boolean> leftShoulderView) { }

}

