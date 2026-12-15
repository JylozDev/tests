namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct PathDataPack
{
	[Key(0)]
	public String[] pathNames; //Field offset: 0x0

	public void Deserialize(ref PathData pathDataPack) { }

	public void Serialize(PathData pathDataPack) { }

}

