namespace Tripolygon.UModelerX.UModelerClassic;

public abstract class PolygonResources
{
	[SerializeField]
	private List<PolygonAndID> polygonsAndIDs_; //Field offset: 0x10
	[SerializeField]
	private ulong instanceID_; //Field offset: 0x18

	protected PolygonResources() { }

	public override void Read(BinaryReader binaryReader) { }

}

