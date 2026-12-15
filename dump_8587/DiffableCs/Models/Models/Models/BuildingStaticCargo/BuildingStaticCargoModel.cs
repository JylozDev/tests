namespace Models.Models.BuildingStaticCargo;

public class BuildingStaticCargoModel : IBuildingCargoModel
{
	private readonly IPrimitiveData<Boolean> _isTaken; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationStaticCargoDescription <Description>k__BackingField; //Field offset: 0x18

	public override bool CanTake
	{
		 get { } //Length: 73
	}

	public override CargoDescription Cargo
	{
		 get { } //Length: 98
	}

	public LocationStaticCargoDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Vector3 Position
	{
		 get { } //Length: 41
	}

	public BuildingStaticCargoModel(IPrimitiveData<Boolean> isTaken, LocationStaticCargoDescription description) { }

	public override bool get_CanTake() { }

	public override CargoDescription get_Cargo() { }

	[CompilerGenerated]
	public LocationStaticCargoDescription get_Description() { }

	public override Vector3 get_Position() { }

	public void Reset() { }

	public override void Take() { }

}

