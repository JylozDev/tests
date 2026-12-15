namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class EdHotspotPoolDataPack : EdExtraPoolDataPack
{
	[Key(0)]
	public Int32[] faceIDs; //Field offset: 0x10
	[Key(1)]
	public Byte[] hotspotChannelData; //Field offset: 0x18

	public EdHotspotPoolDataPack() { }

	public virtual void Deserialize(EdExtraPool pool) { }

	public virtual Type GetPoolType() { }

	public virtual void Serialize(EdExtraPool pool) { }

}

