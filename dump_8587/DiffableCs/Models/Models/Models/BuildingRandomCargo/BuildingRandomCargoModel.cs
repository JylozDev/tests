namespace Models.Models.BuildingRandomCargo;

public class BuildingRandomCargoModel : IBuildingCargoModel
{
	private readonly RandomCargoData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationRandomCargoDescription <Description>k__BackingField; //Field offset: 0x18

	public override bool CanTake
	{
		 get { } //Length: 70
	}

	public override CargoDescription Cargo
	{
		 get { } //Length: 61
	}

	public LocationRandomCargoDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Vector3 Position
	{
		 get { } //Length: 41
	}

	public BuildingRandomCargoModel(RandomCargoData data, LocationRandomCargoDescription description) { }

	public override bool get_CanTake() { }

	public override CargoDescription get_Cargo() { }

	[CompilerGenerated]
	public LocationRandomCargoDescription get_Description() { }

	public override Vector3 get_Position() { }

	public void SetCargo(CargoDescription cargo) { }

	public override void Take() { }

}

