namespace Models.References.Vehicle.Water;

[BinarySerializable]
public class VehicleDrownPointsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Vector3 <DrownPointRelativeToPivot>k__BackingField; //Field offset: 0x20

	public Vector3 DrownPointRelativeToPivot
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public VehicleDrownPointsDescription(string id, int index, in Vector3 drownPointRelativeToPivot) { }

	[CompilerGenerated]
	public Vector3 get_DrownPointRelativeToPivot() { }

}

