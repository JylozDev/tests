namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct EdUVPoolDataPack
{
	[Key(0)]
	public Int32[] vertex; //Field offset: 0x0
	[Key(1)]
	public Vector2[] uvs; //Field offset: 0x8

	internal void Deserialize(EdUVPool uvPool) { }

	public void Serialize(EdUVPool uvPool) { }

}

