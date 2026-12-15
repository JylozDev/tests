namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public class EdFaceTriangulationHintPoolDataPack : EdExtraPoolDataPack
{
	[Key(0)]
	public EdFaceTriangulationHintDataPack[] edFaceTriangulationHints; //Field offset: 0x10

	public EdFaceTriangulationHintPoolDataPack() { }

	public virtual void Deserialize(EdExtraPool pool) { }

	public virtual Type GetPoolType() { }

	public virtual void Serialize(EdExtraPool pool) { }

}

