namespace UMX3rdParty.UnityMeshSimplifier.Internal;

internal struct Vertex : IEquatable<Vertex>
{
	public int index; //Field offset: 0x0
	public Vector3d p; //Field offset: 0x8
	public int tstart; //Field offset: 0x20
	public int tcount; //Field offset: 0x24
	public SymmetricMatrix q; //Field offset: 0x28
	public bool borderEdge; //Field offset: 0x78
	public bool borderCollapsible; //Field offset: 0x79
	public bool uvSeamEdge; //Field offset: 0x7A
	public bool uvFoldoverEdge; //Field offset: 0x7B

	public Vertex(int index, Vector3d p) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(Vertex other) { }

	public virtual int GetHashCode() { }

}

