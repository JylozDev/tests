namespace Tripolygon.UModelerX.Editor.Modelings;

public struct EdgePair : IEquatable<EdgePair>
{
	public int vertexID0; //Field offset: 0x0
	public int vertexID1; //Field offset: 0x4

	public EdgePair(int vertexID0, int vertexID1) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	private override bool System.IEquatable<Tripolygon.UModelerX.Editor.Modelings.EdgePair>.Equals(EdgePair pair) { }

	public virtual string ToString() { }

}

