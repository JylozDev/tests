namespace Models.Models.ShotArgs;

public class ShotArgsModel
{
	private readonly IPrimitiveData<Vector3> _position; //Field offset: 0x10
	private readonly IPrimitiveData<Vector3> _direction; //Field offset: 0x18
	private readonly IPrimitiveData<WeaponDescription> _weapon; //Field offset: 0x20
	[CompilerGenerated]
	private float <ShotStartOffsetFromCamera>k__BackingField; //Field offset: 0x28

	public Vector3 Direction
	{
		 get { } //Length: 207
	}

	public Vector3 Position
	{
		 get { } //Length: 207
	}

	public private float ShotStartOffsetFromCamera
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public WeaponDescription Weapon
	{
		 get { } //Length: 181
	}

	public ShotArgsModel(IPrimitiveData<Vector3> position, IPrimitiveData<Vector3> direction, IPrimitiveData<WeaponDescription> weapon) { }

	public Vector3 get_Direction() { }

	public Vector3 get_Position() { }

	[CompilerGenerated]
	public float get_ShotStartOffsetFromCamera() { }

	public WeaponDescription get_Weapon() { }

	public void Set(in Vector3 position, in Vector3 direction, WeaponDescription weapon, float shotStartOffsetFromCamera) { }

	[CompilerGenerated]
	private void set_ShotStartOffsetFromCamera(float value) { }

}

