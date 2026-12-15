namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct EdLoopPoolDataPack
{
	[Key(0)]
	public Int32[] vertex; //Field offset: 0x0
	[Key(1)]
	public Int32[] edge; //Field offset: 0x8
	[Key(2)]
	public Int32[] face; //Field offset: 0x10
	[Key(3)]
	public Int32[] uv; //Field offset: 0x18
	[Key(4)]
	public Int32[] faceHole; //Field offset: 0x20
	[Key(5)]
	public Int32[] radialPrev; //Field offset: 0x28
	[Key(6)]
	public Int32[] radialNext; //Field offset: 0x30
	[Key(7)]
	public Int32[] loopPrev; //Field offset: 0x38
	[Key(8)]
	public Int32[] loopNext; //Field offset: 0x40
	[Key(9)]
	public Int32[] multiUVChannels; //Field offset: 0x48
	[Key(10)]
	public Int32[] multiUVIDs; //Field offset: 0x50

	internal void Deserialize(EdLoopPool loopPool) { }

	public void Serialize(EdLoopPool loopPool) { }

}

