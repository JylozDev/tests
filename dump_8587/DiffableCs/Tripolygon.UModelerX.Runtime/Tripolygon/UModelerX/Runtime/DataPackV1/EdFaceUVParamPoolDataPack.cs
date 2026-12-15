namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class EdFaceUVParamPoolDataPack : EdExtraPoolDataPack
{
	[Key(0)]
	public EdFaceUVParamDataPack[] faceUVParams; //Field offset: 0x10

	public EdFaceUVParamPoolDataPack() { }

	public virtual void Deserialize(EdExtraPool pool) { }

	public virtual Type GetPoolType() { }

	public virtual void Serialize(EdExtraPool pool) { }

}

