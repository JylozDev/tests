namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct EdFaceHolePoolDataPack
{
	[Key(0)]
	public Int32[] face; //Field offset: 0x0
	[Key(1)]
	public Int32[] entryLoop; //Field offset: 0x8
	[Key(2)]
	public Int32[] nextHole; //Field offset: 0x10
	[Key(3)]
	public Int32[] prevHole; //Field offset: 0x18

	internal void Deserialize(EdFaceHolePool faceHolePool) { }

	public void Serialize(EdFaceHolePool faceHolePool) { }

}

