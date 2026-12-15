namespace Models.Physics.Manifolds.Data.Output;

public struct ManifoldTestOutputPointer
{
	public int StartPointer; //Field offset: 0x0
	public int Size; //Field offset: 0x4
	public int Count; //Field offset: 0x8

	[IsReadOnly]
	public Span<ManifoldPoint> GetSpan(in ManifoldPoint[] memory) { }

	[IsReadOnly]
	public Span<NarrowPhaseContactPointInfo> GetSpan(in NarrowPhaseContactPointInfo[] memory) { }

	[IsReadOnly]
	public Span<ManifoldPoint> GetSpanByCapacity(in ManifoldPoint[] memory) { }

	[IsReadOnly]
	public Span<NarrowPhaseContactPointInfo> GetSpanByCapacity(in NarrowPhaseContactPointInfo[] memory) { }

}

