namespace Tripolygon.UModelerX.Runtime;

public class CollectionCacheContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Comparison<T[]> <>9__12_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <Clear>b__12_0(T[] a, T[] b) { }

	}

	private List<T[]> resetArrayList; //Field offset: 0x0
	private List<T[]> allocateArrayList; //Field offset: 0x0
	private object threadLockArray; //Field offset: 0x0
	private List<List`1<T>> resetListList; //Field offset: 0x0
	private List<List`1<T>> allocateListList; //Field offset: 0x0
	private object threadLockList; //Field offset: 0x0
	private List<HashSet`1<T>> resetHashSetList; //Field offset: 0x0
	private List<HashSet`1<T>> allocateHashSetList; //Field offset: 0x0
	private object threadLockHashSet; //Field offset: 0x0

	public CollectionCacheContainer`1() { }

	public void Clear() { }

	public T[] GetArray(int capacity) { }

	public HashSet<T> GetHashSet() { }

	public List<T> GetList() { }

}

