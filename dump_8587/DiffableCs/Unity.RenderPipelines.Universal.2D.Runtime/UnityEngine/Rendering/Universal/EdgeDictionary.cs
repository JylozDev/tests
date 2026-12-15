namespace UnityEngine.Rendering.Universal;

internal struct EdgeDictionary : IEdgeStore
{
	private class EdgeComparer : IEqualityComparer<ShadowEdge>
	{

		public EdgeComparer() { }

		public override bool Equals(ShadowEdge edge0, ShadowEdge edge1) { }

		public override int GetHashCode(ShadowEdge edge) { }

	}

	private static Dictionary<ShadowEdge, Int32> m_EdgeDictionary; //Field offset: 0x0

	private static EdgeDictionary() { }

	public override NativeArray<ShadowEdge> GetOutsideEdges(NativeArray<Vector3> vertices, NativeArray<Int32> indices) { }

}

