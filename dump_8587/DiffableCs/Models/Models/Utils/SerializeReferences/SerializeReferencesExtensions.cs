namespace Models.Utils.SerializeReferences;

[Extension]
public static class SerializeReferencesExtensions
{
	[CompilerGenerated]
	private sealed class <>c__5
	{
		public static readonly <>c__5<T> <>9; //Field offset: 0x0
		public static Func<T> <>9__5_0; //Field offset: 0x0

		private static <>c__5`1() { }

		public <>c__5`1() { }

		internal T <TryReadEnumItemFunc>b__5_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public ReadOnlyEnum<T> enum; //Field offset: 0x0
		public int index; //Field offset: 0x0

		public <>c__DisplayClass5_0`1() { }

		internal T <TryReadEnumItemFunc>b__1() { }

	}

	internal sealed class ItemReadDelegate : MulticastDelegate
	{

		public ItemReadDelegate`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IBinaryReadStream stream, out T value, AsyncCallback callback, object object) { }

		public override bool EndInvoke(out T value, IAsyncResult result) { }

		public override bool Invoke(IBinaryReadStream stream, out T value) { }

	}

	internal sealed class ItemWriteDelegate : MulticastDelegate
	{

		public ItemWriteDelegate`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IBinaryWriteStream stream, T value, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(IBinaryWriteStream stream, T value) { }

	}


	[Extension]
	public static bool TryReadArray(IBinaryReadStream stream, out T[] array, ItemReadDelegate<T> readFunc) { }

	[Extension]
	public static bool TryReadDictionary(IBinaryReadStream stream, out Dictionary<TKey, TValue>& resultDictionary, ItemReadDelegate<TKey> readKeyFunc, ItemReadDelegate<TValue> readValueFunc) { }

	[Extension]
	public static bool TryReadDictionary(IBinaryReadStream stream, out IReadOnlyDictionary<TKey, TValue>& resultDictionary, ItemReadDelegate<TKey> readKeyFunc, ItemReadDelegate<TValue> readValueFunc) { }

	[Extension]
	public static bool TryReadDictionary(IBinaryReadStream stream, out IDictionary<TKey, TValue>& resultDictionary, ItemReadDelegate<TKey> readKeyFunc, ItemReadDelegate<TValue> readValueFunc) { }

	[Extension]
	public static bool TryReadEnum(IBinaryReadStream stream, Enum<T> enum, ItemReadDelegate<T> readFunc) { }

	[Extension]
	public static bool TryReadEnumItem(IBinaryReadStream stream, ReadOnlyEnum<T> enum, out T item) { }

	[Extension]
	public static bool TryReadEnumItemFunc(IBinaryReadStream stream, ReadOnlyEnum<T> enum, out Func<T>& itemFunc) { }

	[Extension]
	public static bool TryReadfloat3(IBinaryReadStream stream, out float3 value) { }

	[Extension]
	public static bool TryReadHashSet(IBinaryReadStream stream, out HashSet<T>& resultSet, ItemReadDelegate<T> readFunc) { }

	[Extension]
	public static bool TryReadList(IBinaryReadStream stream, out List<T>& resultList, ItemReadDelegate<T> readFunc) { }

	[Extension]
	public static bool TryReadList(IBinaryReadStream stream, out IReadOnlyList<T>& resultList, ItemReadDelegate<T> readFunc) { }

	[Extension]
	public static bool TryReadList(IBinaryReadStream stream, out IList<T>& resultList, ItemReadDelegate<T> readFunc) { }

	[Extension]
	public static bool TryReadNativeArray(IBinaryReadStream stream, out NativeArray<T>& array, ItemReadDelegate<T> readFunc) { }

	[Extension]
	public static void WriteArray(IBinaryWriteStream stream, T[] array, ItemWriteDelegate<T> writeFunc) { }

	[Extension]
	public static void WriteDictionary(IBinaryWriteStream stream, IReadOnlyDictionary<TKey, TValue> dictionary, ItemWriteDelegate<TKey> writeKeyFunc, ItemWriteDelegate<TValue> writeValueFunc) { }

	[Extension]
	public static void WriteEnum(IBinaryWriteStream stream, ReadOnlyEnum<T> enum, ItemWriteDelegate<T> writeFunc) { }

	[Extension]
	public static void WriteEnumItem(IBinaryWriteStream stream, T item) { }

	[Extension]
	public static void Writefloat3(IBinaryWriteStream stream, float3 value) { }

	[Extension]
	public static void WriteHashSet(IBinaryWriteStream stream, HashSet<T> set, ItemWriteDelegate<T> writeFunc) { }

	[Extension]
	public static void WriteList(IBinaryWriteStream stream, IReadOnlyList<T> list, ItemWriteDelegate<T> writeFunc) { }

	[Extension]
	public static void WriteNativeArray(IBinaryWriteStream stream, NativeArray<T> array, ItemWriteDelegate<T> writeFunc) { }

}

