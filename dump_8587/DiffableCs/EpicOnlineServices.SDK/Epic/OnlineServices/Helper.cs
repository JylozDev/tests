namespace Epic.OnlineServices;

public sealed class Helper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Delegate, Boolean> <>9__1_0; //Field offset: 0x8
		public static Func<Int32, KeyValuePair`2<UInt64, PinnedBuffer>, Int32> <>9__63_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <AddCallback>b__1_0(Delegate d) { }

		internal int <GetAllocationCount>b__63_0(int acc, KeyValuePair<UInt64, PinnedBuffer> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__3
	{
		public static readonly <>c__3<TCallbackInfoInternal, TCallback, TCallbackInfo> <>9; //Field offset: 0x0
		public static Func<Delegate, Boolean> <>9__3_0; //Field offset: 0x0

		private static <>c__3`3() { }

		public <>c__3`3() { }

		internal bool <TryGetCallback>b__3_0(Delegate d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__4
	{
		public static readonly <>c__4<TCallbackInfoInternal, TCallback, TCallbackInfo> <>9; //Field offset: 0x0
		public static Func<Delegate, Boolean> <>9__4_0; //Field offset: 0x0

		private static <>c__4`3() { }

		public <>c__4`3() { }

		internal bool <TryGetAndRemoveCallback>b__4_0(Delegate d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__5
	{
		public static readonly <>c__5<TCallbackInfoInternal, TCallback, TCallbackInfo> <>9; //Field offset: 0x0
		public static Func<Delegate, Boolean> <>9__5_0; //Field offset: 0x0

		private static <>c__5`3() { }

		public <>c__5`3() { }

		internal bool <TryGetStructCallback>b__5_0(Delegate d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__8
	{
		public static readonly <>c__8<TCallback> <>9; //Field offset: 0x0
		public static Func<Delegate, Boolean> <>9__8_0; //Field offset: 0x0

		private static <>c__8`1() { }

		public <>c__8`1() { }

		internal bool <TryGetStaticCallback>b__8_0(Delegate d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public ulong notificationId; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal bool <RemoveCallbackByNotificationId>b__0(KeyValuePair<IntPtr, DelegateHolder> pair) { }

	}

	private struct Allocation
	{
		[CompilerGenerated]
		private int <Size>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private object <Cache>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private Nullable<Boolean> <IsArrayItemAllocated>k__BackingField; //Field offset: 0x10

		public private object Cache
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private Nullable<Boolean> IsArrayItemAllocated
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 5
		}

		public private int Size
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 3
			[CompilerGenerated]
			private set { } //Length: 3
		}

		public Allocation(int size, object cache, Nullable<Boolean> isArrayItemAllocated = null) { }

		[CompilerGenerated]
		[IsReadOnly]
		public object get_Cache() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Nullable<Boolean> get_IsArrayItemAllocated() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_Size() { }

		[CompilerGenerated]
		private void set_Cache(object value) { }

		[CompilerGenerated]
		private void set_IsArrayItemAllocated(Nullable<Boolean> value) { }

		[CompilerGenerated]
		private void set_Size(int value) { }

	}

	private class DelegateHolder
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<Delegate, Boolean> <>9__8_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal bool <.ctor>b__8_0(Delegate d) { }

		}

		[CompilerGenerated]
		private List<Delegate> <Delegates>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private Nullable<UInt64> <NotificationId>k__BackingField; //Field offset: 0x18

		public private List<Delegate> Delegates
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public Nullable<UInt64> NotificationId
		{
			[CompilerGenerated]
			 get { } //Length: 11
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public DelegateHolder(Delegate[] delegates) { }

		[CompilerGenerated]
		public List<Delegate> get_Delegates() { }

		[CompilerGenerated]
		public Nullable<UInt64> get_NotificationId() { }

		[CompilerGenerated]
		private void set_Delegates(List<Delegate> value) { }

		[CompilerGenerated]
		public void set_NotificationId(Nullable<UInt64> value) { }

	}

	private struct PinnedBuffer
	{
		[CompilerGenerated]
		private GCHandle <Handle>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private int <RefCount>k__BackingField; //Field offset: 0x8

		public private GCHandle Handle
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public int RefCount
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public PinnedBuffer(GCHandle handle) { }

		[CompilerGenerated]
		[IsReadOnly]
		public GCHandle get_Handle() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_RefCount() { }

		[CompilerGenerated]
		private void set_Handle(GCHandle value) { }

		[CompilerGenerated]
		public void set_RefCount(int value) { }

	}

	private static Dictionary<UInt64, Allocation> s_Allocations; //Field offset: 0x0
	private static Dictionary<UInt64, PinnedBuffer> s_PinnedBuffers; //Field offset: 0x8
	private static Dictionary<IntPtr, DelegateHolder> s_Callbacks; //Field offset: 0x10
	private static Dictionary<String, DelegateHolder> s_StaticCallbacks; //Field offset: 0x18
	private static long s_LastClientDataId; //Field offset: 0x20
	private static Dictionary<IntPtr, Object> s_ClientDatas; //Field offset: 0x28

	private static Helper() { }

	public Helper() { }

	private static IntPtr AddAllocation(T[] array, bool isArrayItemAllocated) { }

	private static IntPtr AddAllocation(int size, T[] cache, Nullable<Boolean> isArrayItemAllocated) { }

	private static IntPtr AddAllocation(int size, T cache) { }

	internal static IntPtr AddAllocation(uint size) { }

	internal static IntPtr AddAllocation(int size) { }

	internal static void AddCallback(out IntPtr clientDataPointer, object clientData, Delegate[] delegates) { }

	internal static void AddCallback(IntPtr clientDataPointer, Delegate[] delegates) { }

	private static IntPtr AddClientData(object clientData) { }

	private static IntPtr AddPinnedBuffer(Utf8String str) { }

	internal static IntPtr AddPinnedBuffer(Byte[] array) { }

	internal static IntPtr AddPinnedBuffer(ArraySegment<Byte> array) { }

	private static IntPtr AddPinnedBuffer(Byte[] buffer, int offset) { }

	internal static void AddStaticCallback(string key, Delegate[] delegates) { }

	internal static void AssignNotificationIdToCallback(IntPtr clientDataPointer, ulong notificationId) { }

	private static void Convert(long from, out Nullable<DateTimeOffset>& to) { }

	private static void Convert(Nullable<DateTimeOffset> from, out long to) { }

	private static void Convert(bool from, out int to) { }

	private static void Convert(int from, out bool to) { }

	private static void Convert(TArray[] from, out uint to) { }

	private static void Convert(ArraySegment<TArray> from, out int to) { }

	private static void Convert(TArray[] from, out int to) { }

	private static void Convert(string from, out Byte[] to, int fromLength) { }

	private static void Convert(Byte[] from, out Utf8String to) { }

	private static void Convert(Handle from, out IntPtr to) { }

	private static void Convert(IntPtr from, out THandle to) { }

	private static void Convert(ArraySegment<T> from, out uint to) { }

	internal static void Copy(Byte[] from, IntPtr to) { }

	internal static void Copy(Utf8String from, IntPtr to) { }

	internal static void Copy(ArraySegment<Byte> from, IntPtr to) { }

	internal static void Dispose(ref IDisposable disposable) { }

	internal static void Dispose(ref TDisposable disposable) { }

	internal static void Dispose(ref IntPtr value) { }

	internal static void Get(IntPtr from, out TPublic[] to, int arrayLength, bool isArrayItemAllocated) { }

	internal static void Get(ref TInternal from, out TPublic to, out IntPtr clientDataPointer) { }

	internal static void Get(IntPtr from, out TPublic to) { }

	internal static void Get(IntPtr from, out Utf8String to) { }

	internal static void Get(IntPtr from, out object to) { }

	internal static void Get(Byte[] from, out Utf8String to) { }

	internal static void Get(IntPtr from, out Nullable<T>& to) { }

	internal static void Get(IntPtr from, out TPublic[] to, uint arrayLength, bool isArrayItemAllocated) { }

	internal static void Get(TInternal[] from, out TPublic[] to) { }

	internal static void Get(IntPtr from, out Nullable<TPublic>& to) { }

	internal static void Get(IntPtr from, out THandle[] to, uint arrayLength) { }

	internal static void Get(TArray[] from, out int to) { }

	internal static void Get(TArray[] from, out uint to) { }

	internal static void Get(IntPtr from, out IntPtr[] to, uint arrayLength) { }

	internal static void Get(ref TInternal from, out TPublic to) { }

	internal static void Get(ref TInternal from, out Nullable<TPublic>& to) { }

	internal static void Get(T from, out Nullable<T>& to) { }

	internal static void Get(Utf8String from, out uint to) { }

	internal static void Get(int from, out bool to) { }

	internal static void Get(int from, out Nullable<Boolean>& to) { }

	internal static void Get(ArraySegment<Byte> from, out uint to) { }

	internal static void Get(bool from, out int to) { }

	internal static void Get(long from, out Nullable<DateTimeOffset>& to) { }

	internal static void Get(IntPtr from, out ArraySegment<Byte>& to, uint arrayLength) { }

	internal static void Get(IntPtr from, out Utf8String[] to, int arrayLength, bool isArrayItemAllocated) { }

	internal static void Get(IntPtr from, out Utf8String[] to, uint arrayLength, bool isArrayItemAllocated) { }

	internal static void Get(IntPtr from, out THandle to) { }

	internal static void Get(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated) { }

	internal static void Get(IntPtr from, out T[] to, uint arrayLength, bool isArrayItemAllocated) { }

	private static void GetAllocation(IntPtr source, out T target) { }

	private static void GetAllocation(IntPtr source, out Nullable<T>& target) { }

	private static void GetAllocation(IntPtr source, out THandle[] target, int arrayLength) { }

	private static void GetAllocation(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated) { }

	private static void GetAllocation(IntPtr source, out Utf8String target) { }

	public static int GetAllocationCount() { }

	private static int GetAnsiStringLength(Byte[] bytes) { }

	private static int GetAnsiStringLength(IntPtr pointer) { }

	private static object GetClientData(IntPtr clientDataPointer) { }

	private static void RemoveAllocation(ref IntPtr pointer) { }

	internal static void RemoveCallback(IntPtr clientDataPointer) { }

	internal static void RemoveCallbackByNotificationId(ulong notificationId) { }

	private static void RemoveClientData(IntPtr clientDataPointer) { }

	private static void RemovePinnedBuffer(ref IntPtr pointer) { }

	internal static void Set(Utf8String[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated) { }

	internal static void Set(Nullable<TPublic> from, ref TInternal to) { }

	internal static void Set(Nullable<TPublic> from, ref IntPtr to) { }

	internal static void Set(ref TPublic from, ref TInternal to) { }

	internal static void Set(Utf8String from, ref Byte[] to, int stringLength) { }

	internal static void Set(bool from, ref int to) { }

	internal static void Set(Nullable<DateTimeOffset> from, ref long to) { }

	internal static void Set(T[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated) { }

	internal static void Set(T[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated) { }

	internal static void Set(ArraySegment<Byte> from, ref IntPtr to, out uint arrayLength) { }

	internal static void Set(T[] from, ref IntPtr to, bool isArrayItemAllocated) { }

	internal static void Set(object from, ref IntPtr to) { }

	internal static void Set(Utf8String from, ref IntPtr to) { }

	internal static void Set(Nullable<T> from, ref IntPtr to) { }

	internal static void Set(T from, ref IntPtr to) { }

	internal static void Set(Nullable<Boolean> from, ref int to) { }

	internal static void Set(Nullable<T> from, ref Nullable<T>& to) { }

	internal static void Set(Nullable<T> from, ref T to) { }

	internal static void Set(T from, ref Nullable<T>& to) { }

	internal static void Set(TPublic[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated) { }

	internal static void Set(TPublic[] from, ref IntPtr to, out int arrayLength, bool isArrayItemAllocated) { }

	internal static void Set(TPublic from, ref IntPtr to) { }

	internal static void Set(Handle from, ref IntPtr to) { }

	internal static void Set(Utf8String[] from, ref IntPtr to, out uint arrayLength, bool isArrayItemAllocated) { }

	private static bool TryGetAllocationCache(IntPtr pointer, out object cache) { }

	internal static bool TryGetAndRemoveCallback(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) { }

	internal static bool TryGetCallback(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) { }

	internal static bool TryGetStaticCallback(string key, out TCallback callback) { }

	internal static bool TryGetStructCallback(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) { }

}

