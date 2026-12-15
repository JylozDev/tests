namespace Tripolygon.UModelerX.UModelerClassic;

public class SmoothingGroup : PolygonResources
{
	[SerializeField]
	public string name; //Field offset: 0x20

	public SmoothingGroup() { }

	public virtual void Read(BinaryReader binaryReader) { }

}

