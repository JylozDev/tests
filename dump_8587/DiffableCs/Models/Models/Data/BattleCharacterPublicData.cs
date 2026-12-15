namespace Models.Data;

public class BattleCharacterPublicData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <ShotPosition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <ShotDirection>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<WeaponDescription> <ShotWeapon>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasArmor>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<VehicleTypeDescription> <VehicleType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Byte> <MeleeAttackSurfaceHit>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Nickname>k__BackingField; //Field offset: 0x50

	public IPrimitiveData<Boolean> HasArmor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Byte> MeleeAttackSurfaceHit
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Vector3> ShotDirection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Vector3> ShotPosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<WeaponDescription> ShotWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<VehicleTypeDescription> VehicleType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterPublicData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasArmor() { }

	[CompilerGenerated]
	public IPrimitiveData<Byte> get_MeleeAttackSurfaceHit() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Nickname() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_ShotDirection() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_ShotPosition() { }

	[CompilerGenerated]
	public IPrimitiveData<WeaponDescription> get_ShotWeapon() { }

	[CompilerGenerated]
	public IPrimitiveData<VehicleTypeDescription> get_VehicleType() { }

}

