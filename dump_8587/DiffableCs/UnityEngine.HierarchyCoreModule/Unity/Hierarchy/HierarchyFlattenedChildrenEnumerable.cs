namespace Unity.Hierarchy;

[IsReadOnly]
public struct HierarchyFlattenedChildrenEnumerable
{
	internal struct Enumerator
	{
		private readonly HierarchyFlattenedChildrenEnumerable m_Enumerable; //Field offset: 0x0
		private readonly int m_End; //Field offset: 0x30
		private readonly int m_Depth; //Field offset: 0x34
		private readonly int m_Version; //Field offset: 0x38
		private int m_Current; //Field offset: 0x3C

		[IsReadOnly]
		public HierarchyFlattenedNode Current
		{
			 get { } //Length: 92
		}

		internal Enumerator(HierarchyFlattenedChildrenEnumerable enumerable) { }

		public HierarchyFlattenedNode get_Current() { }

		public bool MoveNext() { }

		private void ThrowIfVersionChanged() { }

	}

	private readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x0
	private readonly HierarchyFlattenedNode m_ParentNode; //Field offset: 0x8
	private readonly int m_ParentIndex; //Field offset: 0x2C

	internal HierarchyFlattenedChildrenEnumerable(HierarchyFlattened hierarchyFlattened, in HierarchyNode node) { }

	public Enumerator GetEnumerator() { }

}

