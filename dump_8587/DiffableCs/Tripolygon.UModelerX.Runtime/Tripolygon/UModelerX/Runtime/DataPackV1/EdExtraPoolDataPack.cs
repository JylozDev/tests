namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
[Union(0, typeof(EdEdgeFlagPoolDataPack))]
[Union(1, typeof(EdFaceColorPoolDataPack))]
[Union(2, typeof(EdCustomNormalPoolDataPack))]
[Union(3, typeof(EdFaceUVParamPoolDataPack))]
[Union(4, typeof(EdFaceTriangulationHintPoolDataPack))]
[Union(5, typeof(EdHotspotPoolDataPack))]
public abstract class EdExtraPoolDataPack
{

	protected EdExtraPoolDataPack() { }

	public abstract void Deserialize(EdExtraPool pool) { }

	public abstract Type GetPoolType() { }

	public abstract void Serialize(EdExtraPool pool) { }

}

