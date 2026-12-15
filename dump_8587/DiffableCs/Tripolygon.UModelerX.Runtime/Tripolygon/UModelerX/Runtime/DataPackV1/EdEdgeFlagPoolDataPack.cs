namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class EdEdgeFlagPoolDataPack : EdExtraPoolDataPack
{
	[Key(0)]
	public Int32[] edgeIDs; //Field offset: 0x10
	[Key(1)]
	public EdgeFlag[] edgeFlags; //Field offset: 0x18

	public EdEdgeFlagPoolDataPack() { }

	public virtual void Deserialize(EdExtraPool pool) { }

	public virtual Type GetPoolType() { }

	public virtual void Serialize(EdExtraPool pool) { }

}

