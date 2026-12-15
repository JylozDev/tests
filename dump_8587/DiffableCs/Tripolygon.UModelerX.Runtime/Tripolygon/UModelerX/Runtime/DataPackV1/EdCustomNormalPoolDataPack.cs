namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class EdCustomNormalPoolDataPack : EdExtraPoolDataPack
{
	[Key(0)]
	public Int32[] loopIDs; //Field offset: 0x10
	[Key(1)]
	public Quaternion[] customNormals; //Field offset: 0x18

	public EdCustomNormalPoolDataPack() { }

	public virtual void Deserialize(EdExtraPool pool) { }

	public virtual Type GetPoolType() { }

	public virtual void Serialize(EdExtraPool pool) { }

}

