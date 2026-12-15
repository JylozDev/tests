namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponAimCameraDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly TripodDescription <Stand>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TripodDescription <Crouch>k__BackingField; //Field offset: 0x38

	public TripodDescription Crouch
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public TripodDescription Stand
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public WeaponAimCameraDescription(string id, int index, TripodDescription stand, TripodDescription crouch) { }

	[CompilerGenerated]
	public TripodDescription get_Crouch() { }

	[CompilerGenerated]
	public TripodDescription get_Stand() { }

}

