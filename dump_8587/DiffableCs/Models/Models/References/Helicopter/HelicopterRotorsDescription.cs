namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterRotorsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Vector3 <MainRotorLocalPositionRelativeToPivot>k__BackingField; //Field offset: 0x20

	public Vector3 MainRotorLocalPositionRelativeToPivot
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public HelicopterRotorsDescription(string id, int index, in Vector3 mainRotorLocalPositionRelativeToPivot) { }

	[CompilerGenerated]
	public Vector3 get_MainRotorLocalPositionRelativeToPivot() { }

}

