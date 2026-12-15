namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct EdNormalPoolDataPack
{
	[Key(0)]
	public Int32[] loopID; //Field offset: 0x0
	[Key(1)]
	public Quaternion[] normal; //Field offset: 0x8

	internal void Deserialize(EdNormalPool normalPool) { }

	public void Serialize(EdNormalPool edNormalPool) { }

}

