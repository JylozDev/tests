namespace UMX3rdParty.Clipper2Lib;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct LocalMinima
{
	public readonly Vertex vertex; //Field offset: 0x0
	public readonly PathType polytype; //Field offset: 0x8
	public readonly bool isOpen; //Field offset: 0xC

	public LocalMinima(Vertex vertex, PathType polytype, bool isOpen = false) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(LocalMinima lm1, LocalMinima lm2) { }

	public static bool op_Inequality(LocalMinima lm1, LocalMinima lm2) { }

}

