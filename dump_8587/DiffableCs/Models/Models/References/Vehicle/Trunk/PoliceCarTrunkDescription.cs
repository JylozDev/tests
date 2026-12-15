namespace Models.References.Vehicle.Trunk;

[BinarySerializable]
public class PoliceCarTrunkDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CarTrunkDescription> <CarTrunkFunc>k__BackingField; //Field offset: 0x20

	public CarTrunkDescription CarTrunk
	{
		 get { } //Length: 37
	}

	public Func<CarTrunkDescription> CarTrunkFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PoliceCarTrunkDescription(string id, int index, Func<CarTrunkDescription> carTrunkFunc) { }

	public CarTrunkDescription get_CarTrunk() { }

	[CompilerGenerated]
	public Func<CarTrunkDescription> get_CarTrunkFunc() { }

}

