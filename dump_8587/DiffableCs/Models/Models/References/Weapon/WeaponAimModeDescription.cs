namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponAimModeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<WeaponAimCameraDescription> <CameraFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly WeaponShotPositionDescription <ShotPosition>k__BackingField; //Field offset: 0x28

	public WeaponAimCameraDescription Camera
	{
		 get { } //Length: 37
	}

	public Func<WeaponAimCameraDescription> CameraFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponShotPositionDescription ShotPosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponAimModeDescription(string id, int index, Func<WeaponAimCameraDescription> cameraFunc, WeaponShotPositionDescription shotPosition) { }

	public WeaponAimCameraDescription get_Camera() { }

	[CompilerGenerated]
	public Func<WeaponAimCameraDescription> get_CameraFunc() { }

	[CompilerGenerated]
	public WeaponShotPositionDescription get_ShotPosition() { }

}

