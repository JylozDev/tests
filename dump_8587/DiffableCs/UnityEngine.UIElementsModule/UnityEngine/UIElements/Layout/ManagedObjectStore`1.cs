namespace UnityEngine.UIElements.Layout;

internal class ManagedObjectStore
{
	private readonly int m_ChunkSize; //Field offset: 0x0
	private int m_Length; //Field offset: 0x0
	private readonly List<T[]> m_Chunks; //Field offset: 0x0
	private readonly Queue<Int32> m_Free; //Field offset: 0x0

	public ManagedObjectStore`1(int chunkSize = 2048) { }

	public T GetValue(int index) { }

	public void UpdateValue(ref int index, T value) { }

}

