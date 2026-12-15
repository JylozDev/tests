namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct EdFacePoolDataPack
{
	[Key(0)]
	public Int32[] entryLoop; //Field offset: 0x0
	[Key(1)]
	public Int32[] entryHole; //Field offset: 0x8
	[Key(2)]
	public EEdRenderableFlag[] renderableFlags; //Field offset: 0x10
	[Key(3)]
	public Int32[] smoothingMask; //Field offset: 0x18
	[Key(5)]
	public Int32[] matID; //Field offset: 0x20

	internal void Deserialize(EdFacePool facePool) { }

	public void Serialize(EdFacePool facePool) { }

}

