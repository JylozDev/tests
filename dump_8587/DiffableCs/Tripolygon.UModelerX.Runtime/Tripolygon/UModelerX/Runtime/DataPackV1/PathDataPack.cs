namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct PathDataPack
{
	[Key(0)]
	public String[] pathNames; //Field offset: 0x0

	public void Deserialize(ref PathData pathDataPack) { }

	public bool IsEmpty() { }

	public void Serialize(PathData pathDataPack) { }

}

