namespace Unity.Hierarchy;

[IsReadOnly]
public struct HierarchyViewModelNodesEnumerable
{
	internal struct Enumerator
	{
		private readonly HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x0
		private readonly Predicate m_Predicate; //Field offset: 0x8
		private readonly HierarchyNodeFlags m_Flags; //Field offset: 0x10
		private readonly ReadOnlyNativeVector<HierarchyFlattenedNode> m_FlattenedNodes; //Field offset: 0x18
		private readonly int m_Version; //Field offset: 0x28
		private int m_Index; //Field offset: 0x2C

		[IsReadOnly]
		public HierarchyNode Current
		{
			 get { } //Length: 71
		}

		internal Enumerator(HierarchyViewModelNodesEnumerable enumerable) { }

		public HierarchyNode get_Current() { }

		public bool MoveNext() { }

		private void ThrowIfVersionChanged() { }

	}

	public sealed class Predicate : MulticastDelegate
	{

		public Predicate(object object, IntPtr method) { }

		public override bool Invoke(in HierarchyNode node, HierarchyNodeFlags flags) { }

	}

	private readonly HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x0
	private readonly Predicate m_Predicate; //Field offset: 0x8
	private readonly HierarchyNodeFlags m_Flags; //Field offset: 0x10

	internal HierarchyViewModelNodesEnumerable(HierarchyViewModel viewModel, HierarchyNodeFlags flags, Predicate predicate) { }

	public Enumerator GetEnumerator() { }

}

