namespace Mono.Data.Sqlite;

internal static class SqliteConnectionPool
{
	public class Pool
	{
		internal readonly Queue<WeakReference> Queue; //Field offset: 0x10
		internal int PoolVersion; //Field offset: 0x18
		internal int MaxPoolSize; //Field offset: 0x1C

		internal Pool(int version, int maxSize) { }

	}

	private static SortedList<String, Pool> _connections; //Field offset: 0x0
	private static int _poolVersion; //Field offset: 0x8

	private static SqliteConnectionPool() { }

	internal static void Add(string fileName, SqliteConnectionHandle hdl, int version) { }

	internal static SqliteConnectionHandle Remove(string fileName, int maxPoolSize, out int version) { }

	private static void ResizePool(Pool queue, bool forAdding) { }

}

