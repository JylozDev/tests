namespace Tripolygon.UModelerX.UModelerClassic;

public class UVIsland : PolygonResources
{
	[SerializeField]
	public bool selected; //Field offset: 0x20

	public UVIsland() { }

	public virtual void Read(BinaryReader binaryReader) { }

}

