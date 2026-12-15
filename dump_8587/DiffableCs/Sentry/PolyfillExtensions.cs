//Type is in global namespace

[DebuggerNonUserCode]
[EditorBrowsable(EditorBrowsableState::Never (1))]
[ExcludeFromCodeCoverage]
[Extension]
internal static class PolyfillExtensions
{
	[CompilerGenerated]
	[DebuggerNonUserCode]
	private sealed class <<Chunk>g__ChunkIterator|40_0>d : IEnumerable<TSource[]>, IEnumerable, IEnumerator<TSource[]>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TSource[] <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private int size; //Field offset: 0x0
		public int <>3__size; //Field offset: 0x0
		private IEnumerator<TSource> <e>5__2; //Field offset: 0x0
		private int <arraySize>5__3; //Field offset: 0x0
		private int <i>5__4; //Field offset: 0x0

		private override TSource[] System.Collections.Generic.IEnumerator<TSource[]>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <<Chunk>g__ChunkIterator|40_0>d`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TSource[]> System.Collections.Generic.IEnumerable<TSource[]>.GetEnumerator() { }

		[DebuggerHidden]
		private override TSource[] System.Collections.Generic.IEnumerator<TSource[]>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<FieldInfo, NullabilityInfo> <>9__7_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<EventInfo, NullabilityInfo> <>9__10_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<PropertyInfo, NullabilityInfo> <>9__13_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<ParameterInfo, NullabilityInfo> <>9__16_0; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Action<Object, CancellationToken> <>9__69_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal NullabilityInfo <GetNullabilityInfo>b__10_0(EventInfo inner) { }

		[NullableContext(1)]
		internal NullabilityInfo <GetNullabilityInfo>b__13_0(PropertyInfo inner) { }

		[NullableContext(1)]
		internal NullabilityInfo <GetNullabilityInfo>b__16_0(ParameterInfo inner) { }

		[NullableContext(1)]
		internal NullabilityInfo <GetNullabilityInfo>b__7_0(FieldInfo inner) { }

		[NullableContext(2)]
		internal void <WaitForExitAsync>b__69_1(object s, CancellationToken cancellationToken) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public Action<Object, CancellationToken> callback; //Field offset: 0x10
		public CancellationToken target; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal void <Register>b__0(object data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public Action<Object, CancellationToken> callback; //Field offset: 0x10
		public CancellationToken target; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		[NullableContext(1)]
		internal void <UnsafeRegister>b__0(object data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public CancellationTokenSource target; //Field offset: 0x10

		public <>c__DisplayClass25_0() { }

		internal void <CancelAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass69_0
	{
		public TaskCompletionSource<Object> tcs; //Field offset: 0x10

		public <>c__DisplayClass69_0() { }

		internal void <WaitForExitAsync>b__0(object _, EventArgs _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass89_0
	{
		public CancellationToken cancellationToken; //Field offset: 0x10
		public Task delayTask; //Field offset: 0x18
		public TimeSpan timeout; //Field offset: 0x20
		public Task target; //Field offset: 0x28

		public <>c__DisplayClass89_0() { }

		internal Task <WaitAsync>b__0(Task<Task> completedTask) { }

	}

	[CompilerGenerated]
	[DebuggerNonUserCode]
	private sealed class <Except>d__38 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		private TSource item; //Field offset: 0x0
		public TSource <>3__item; //Field offset: 0x0
		private IEnumerable<TSource> target; //Field offset: 0x0
		public IEnumerable<TSource> <>3__target; //Field offset: 0x0
		private HashSet<TSource> <set>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private override TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 172
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 173
		}

		[DebuggerHidden]
		public <Except>d__38`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct <GetByteArrayAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		public HttpClient target; //Field offset: 0x20
		public string requestUri; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private HttpResponseMessage <response>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter<Byte[]> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct <GetStreamAsync>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Stream> <>t__builder; //Field offset: 0x8
		public HttpClient target; //Field offset: 0x20
		public string requestUri; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Stream> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct <GetStringAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public HttpClient target; //Field offset: 0x20
		public string requestUri; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private HttpResponseMessage <response>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter<String> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct <WaitAsync>d__92 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<TResult> <>t__builder; //Field offset: 0x0
		public Task<TResult> target; //Field offset: 0x0
		public TimeSpan timeout; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		private TaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[DebuggerNonUserCode]
	private struct <WaitForExitAsync>d__69 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Process target; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private EventHandler <handler>5__2; //Field offset: 0x30
		private CancellationTokenRegistration <>7__wrap2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	private static ConcurrentDictionary<ParameterInfo, NullabilityInfo> parameterCache; //Field offset: 0x0
	private const long TicksPerMicrosecond = 10000000; //Field offset: 0x0
	private const uint MaxSupportedTimeout = 4294967294; //Field offset: 0x0
	[Nullable(1)]
	private static ConcurrentDictionary<PropertyInfo, NullabilityInfo> propertyCache; //Field offset: 0x8
	[Nullable(1)]
	private static ConcurrentDictionary<EventInfo, NullabilityInfo> eventCache; //Field offset: 0x10
	[Nullable(1)]
	private static ConcurrentDictionary<FieldInfo, NullabilityInfo> fieldCache; //Field offset: 0x18

	private static PolyfillExtensions() { }

	[CompilerGenerated]
	[IteratorStateMachine(typeof(<<Chunk>g__ChunkIterator|40_0>d`2))]
	internal static IEnumerable<TSource[]> <Chunk>g__ChunkIterator|40_0(IEnumerable<TSource> source, int size) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetime.addmicroseconds")]
	[Extension]
	public static DateTime AddMicroseconds(DateTime target, double microseconds) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset.addmicroseconds")]
	[Extension]
	public static DateTimeOffset AddMicroseconds(DateTimeOffset target, double microseconds) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder.append#system-text-stringbuilder-append(system-readonlyspan((system-char)))")]
	[Extension]
	public static StringBuilder Append(StringBuilder target, ReadOnlySpan<Char> value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokensource.cancelasync")]
	[Extension]
	public static Task CancelAsync(CancellationTokenSource target) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.chunk")]
	[Extension]
	public static IEnumerable<TSource[]> Chunk(IEnumerable<TSource> source, int size) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.contains#system-memoryextensions-contains-1(system-readonlyspan((-0))-0)")]
	[Extension]
	public static bool Contains(ReadOnlySpan<T> target, T value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.contains#system-memoryextensions-contains-1(system-span((-0))-0)")]
	[Extension]
	public static bool Contains(Span<T> target, T value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	[Extension]
	public static bool Contains(string target, char value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-string-system-stringcomparison)")]
	[Extension]
	public static bool Contains(string target, string value, StringComparison comparisonType) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.copyto")]
	[Extension]
	public static void CopyTo(string target, Span<Char> destination) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder.copyto#system-text-stringbuilder-copyto(system-int32-system-span((system-char))-system-int32)")]
	[Extension]
	public static void CopyTo(StringBuilder target, int sourceIndex, Span<Char> destination, int count) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.copytoasync#system-io-stream-copytoasync(system-io-stream-system-threading-cancellationtoken)")]
	[Extension]
	public static Task CopyToAsync(Stream target, Stream destination, CancellationToken cancellationToken = null) { }

	private static bool CopyToSpan(Span<Char> destination, out int charsWritten, string result) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2.deconstruct")]
	[Extension]
	public static void Deconstruct(KeyValuePair<TKey, TValue> target, out TKey key, out TValue value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.endswith#system-memoryextensions-endswith-1(system-span((-0))-system-readonlyspan((-0)))")]
	[Extension]
	public static bool EndsWith(Span<Char> target, string other) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.endswith#system-memoryextensions-endswith-1(system-readonlyspan((-0))-system-readonlyspan((-0)))")]
	[Extension]
	public static bool EndsWith(ReadOnlySpan<Char> target, string other, StringComparison comparison = 0) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	[Extension]
	public static bool EndsWith(string target, char value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder.equals#system-text-stringbuilder-equals(system-readonlyspan((system-char)))")]
	[Extension]
	public static bool Equals(StringBuilder target, ReadOnlySpan<Char> span) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.except?view=net-8.0#system-linq-enumerable-except-1(system-collections-generic-ienumerable((-0))-system-collections-generic-ienumerable((-0)))")]
	[Extension]
	public static IEnumerable<TSource> Except(IEnumerable<TSource> target, TSource item) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.except#system-linq-enumerable-except-1(system-collections-generic-ienumerable((-0))-system-collections-generic-ienumerable((-0))-system-collections-generic-iequalitycomparer((-0)))")]
	[Extension]
	public static IEnumerable<TSource> Except(IEnumerable<TSource> target, IEqualityComparer<TSource> comparer, TSource[] items) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.except#system-linq-enumerable-except-1(system-collections-generic-ienumerable((-0))-system-collections-generic-ienumerable((-0))-system-collections-generic-iequalitycomparer((-0)))")]
	[Extension]
	[IteratorStateMachine(typeof(<Except>d__38`1))]
	public static IEnumerable<TSource> Except(IEnumerable<TSource> target, TSource item, IEqualityComparer<TSource> comparer) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.except?view=net-8.0#system-linq-enumerable-except-1(system-collections-generic-ienumerable((-0))-system-collections-generic-ienumerable((-0)))")]
	[Extension]
	public static IEnumerable<TSource> Except(IEnumerable<TSource> target, TSource[] items) { }

	private static StringComparer FromComparison(StringComparison comparison) { }

	[AsyncStateMachine(typeof(<GetByteArrayAsync>d__29))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getbytearrayasync#system-net-http-httpclient-getbytearrayasync(system-string-system-threading-cancellationtoken)")]
	[Extension]
	public static Task<Byte[]> GetByteArrayAsync(HttpClient target, string requestUri, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getbytearrayasync#system-net-http-httpclient-getbytearrayasync(system-uri-system-threading-cancellationtoken)")]
	[Extension]
	public static Task<Byte[]> GetByteArrayAsync(HttpClient target, Uri requestUri, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.gethashcode#system-string-gethashcode(system-stringcomparison)")]
	[Extension]
	public static int GetHashCode(string target, StringComparison comparisonType) { }

	[NullableContext(1)]
	private static NullabilityState GetKnownState(string name, NullabilityInfo nullability) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.type.getmemberwithsamemetadatadefinitionas")]
	[Extension]
	internal static MemberInfo GetMemberWithSameMetadataDefinitionAs(Type type, MemberInfo member) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityState GetNullability(EventInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityState GetNullability(MemberInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityState GetNullability(ParameterInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityState GetNullability(FieldInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityState GetNullability(PropertyInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(MemberInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(EventInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(ParameterInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(PropertyInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static NullabilityInfo GetNullabilityInfo(FieldInfo info) { }

	[NullableContext(1)]
	private static NullabilityState GetReadOrWriteState(NullabilityInfo nullability) { }

	[AsyncStateMachine(typeof(<GetStreamAsync>d__27))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstreamasync#system-net-http-httpclient-getstreamasync(system-string-system-threading-cancellationtoken)")]
	[Extension]
	public static Task<Stream> GetStreamAsync(HttpClient target, string requestUri, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstreamasync#system-net-http-httpclient-getstreamasync(system-uri-system-threading-cancellationtoken)")]
	[Extension]
	public static Task<Stream> GetStreamAsync(HttpClient target, Uri requestUri, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstringasync#system-net-http-httpclient-getstringasync(system-uri-system-threading-cancellationtoken)")]
	[Extension]
	public static Task<String> GetStringAsync(HttpClient target, Uri requestUri, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<GetStringAsync>d__31))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstringasync#system-net-http-httpclient-getstringasync(system-string-system-threading-cancellationtoken)")]
	[Extension]
	public static Task<String> GetStringAsync(HttpClient target, string requestUri, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault")]
	[Extension]
	public static TValue GetValueOrDefault(IReadOnlyDictionary<TKey, TValue> target, TKey key) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault#system-collections-generic-collectionextensions-getvalueordefault-2(system-collections-generic-ireadonlydictionary((-0-1))-0-1)")]
	[Extension]
	public static TValue GetValueOrDefault(IReadOnlyDictionary<TKey, TValue> target, TKey key, TValue defaultValue = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.reflection.memberinfo.hassamemetadatadefinitionas")]
	[Extension]
	public static bool HasSameMetadataDefinitionAs(MemberInfo target, MemberInfo other) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.type.isgenericmethodparameter")]
	[Extension]
	public static bool IsGenericMethodParameter(Type target) { }

	[Extension]
	[NullableContext(1)]
	public static bool IsNullable(ParameterInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static bool IsNullable(PropertyInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static bool IsNullable(EventInfo info) { }

	[NullableContext(1)]
	private static bool IsNullable(string name, NullabilityInfo nullability) { }

	[Extension]
	[NullableContext(1)]
	public static bool IsNullable(MemberInfo info) { }

	[Extension]
	[NullableContext(1)]
	public static bool IsNullable(FieldInfo info) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.maxby?view=net-8.0#system-linq-enumerable-maxby-2(system-collections-generic-ienumerable((-0))-system-func((-0-1))-system-collections-generic-icomparer((-1)))")]
	[Extension]
	public static TSource MaxBy(IEnumerable<TSource> target, Func<TSource, TKey> keySelector, IComparer<TKey> comparer) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.maxby#system-linq-enumerable-maxby-2(system-collections-generic-ienumerable((-0))-system-func((-0-1)))")]
	[Extension]
	public static TSource MaxBy(IEnumerable<TSource> target, Func<TSource, TKey> keySelector) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetime.microsecond")]
	[Extension]
	public static int Microsecond(DateTime target) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset.microsecond")]
	[Extension]
	public static int Microsecond(DateTimeOffset target) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.timespan.microseconds")]
	[Extension]
	public static int Microseconds(TimeSpan target) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.minby?view=net-8.0#system-linq-enumerable-minby-2(system-collections-generic-ienumerable((-0))-system-func((-0-1))-system-collections-generic-icomparer((-1)))")]
	[Extension]
	public static TSource MinBy(IEnumerable<TSource> target, Func<TSource, TKey> keySelector, IComparer<TKey> comparer) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.minby#system-linq-enumerable-minby-2(system-collections-generic-ienumerable((-0))-system-func((-0-1)))")]
	[Extension]
	public static TSource MinBy(IEnumerable<TSource> target, Func<TSource, TKey> keySelector) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetime.nanosecond")]
	[Extension]
	public static int Nanosecond(DateTime target) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset.nanosecond")]
	[Extension]
	public static int Nanosecond(DateTimeOffset target) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.timespan.nanoseconds")]
	[Extension]
	public static int Nanoseconds(TimeSpan target) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasbytearrayasync#system-net-http-httpcontent-readasbytearrayasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<Byte[]> ReadAsByteArrayAsync(HttpContent target, CancellationToken cancellationToken = null) { }

	[Extension]
	[NullableContext(1)]
	public static Stream ReadAsStream(HttpContent content, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstreamasync#system-net-http-httpcontent-readasstreamasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<Stream> ReadAsStreamAsync(HttpContent target, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstringasync#system-net-http-httpcontent-readasstringasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<String> ReadAsStringAsync(HttpContent target, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.readasync#system-io-stream-readasync(system-memory((system-byte))-system-threading-cancellationtoken)")]
	[Extension]
	public static ValueTask<Int32> ReadAsync(Stream target, Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textreader.readasync#system-io-textreader-readasync(system-memory((system-char))-system-threading-cancellationtoken)")]
	[Extension]
	public static ValueTask<Int32> ReadAsync(TextReader target, Memory<Char> buffer, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textreader.readtoendasync#system-io-textreader-readlineasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<String> ReadLineAsync(TextReader target, CancellationToken cancellationToken) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textreader.readtoendasync#system-io-textreader-readtoendasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<String> ReadToEndAsync(TextReader target, CancellationToken cancellationToken) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken.register#system-threading-cancellationtoken-register(system-action((system-object-system-threading-cancellationtoken))-system-object)")]
	[Extension]
	[NullableContext(2)]
	public static CancellationTokenRegistration Register(CancellationToken target, Action<Object, CancellationToken> callback, object state) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2.remove")]
	[Extension]
	public static bool Remove(Dictionary<TKey, TValue> target, TKey key, out TValue value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.sequenceequal#system-memoryextensions-sequenceequal-1(system-readonlyspan((-0))-system-readonlyspan((-0)))")]
	[Extension]
	public static bool SequenceEqual(ReadOnlySpan<Char> target, string other) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.sequenceequal#system-memoryextensions-sequenceequal-1(system-span((-0))-system-readonlyspan((-0)))")]
	[Extension]
	public static bool SequenceEqual(Span<Char> target, string other) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.skiplast")]
	[Extension]
	public static IEnumerable<TSource> SkipLast(IEnumerable<TSource> target, int count) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.split#system-string-split(system-char-system-stringsplitoptions)")]
	[Extension]
	public static String[] Split(string target, char separator, StringSplitOptions options = 0) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.split#system-string-split(system-char-system-int32-system-stringsplitoptions)")]
	[Extension]
	public static String[] Split(string target, char separator, int count, StringSplitOptions options = 0) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.startswith#system-memoryextensions-startswith-1(system-readonlyspan((-0))-system-readonlyspan((-0)))")]
	[Extension]
	public static bool StartsWith(ReadOnlySpan<Char> target, string other, StringComparison comparison = 0) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.startswith#system-memoryextensions-startswith-1(system-span((-0))-system-readonlyspan((-0)))")]
	[Extension]
	public static bool StartsWith(Span<Char> target, string other) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	[Extension]
	public static bool StartsWith(string target, char value) { }

	[Extension]
	private static long TicksComponent(DateTime target) { }

	[Extension]
	private static long TicksComponent(DateTimeOffset target) { }

	[Extension]
	private static long TicksComponent(TimeSpan target) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.trycopyto")]
	[Extension]
	public static bool TryCopyTo(string target, Span<Char> destination) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.boolean.tryformat")]
	[Extension]
	public static bool TryFormat(bool target, Span<Char> destination, out int charsWritten) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.decimal.tryformat")]
	[Extension]
	public static bool TryFormat(decimal target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.double.tryformat")]
	[Extension]
	public static bool TryFormat(double target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.single.tryformat")]
	[Extension]
	public static bool TryFormat(float target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tryformat")]
	[Extension]
	public static bool TryFormat(DateTime target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.uint64.tryformat")]
	[Extension]
	public static bool TryFormat(ulong target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.int64.tryformat")]
	[Extension]
	public static bool TryFormat(long target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.uint32.tryformat")]
	[Extension]
	public static bool TryFormat(uint target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset.tryformat")]
	[Extension]
	public static bool TryFormat(DateTimeOffset target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.int32.tryformat")]
	[Extension]
	public static bool TryFormat(int target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.byte.tryformat")]
	[Extension]
	public static bool TryFormat(byte target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.int16.tryformat")]
	[Extension]
	public static bool TryFormat(short target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.uint16.tryformat")]
	[Extension]
	public static bool TryFormat(ushort target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.sbyte.tryformat")]
	[Extension]
	public static bool TryFormat(sbyte target, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Extension]
	public static bool TryWriteBytes(Guid guid, Span<Byte> destination, bool bigEndian, out int bytesWritten) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken.unsaferegister#system-threading-cancellationtoken-unsaferegister(system-action((system-object-system-threading-cancellationtoken))-system-object)")]
	[Extension]
	[NullableContext(2)]
	public static CancellationTokenRegistration UnsafeRegister(CancellationToken target, Action<Object, CancellationToken> callback, object state) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken.unsaferegister#system-threading-cancellationtoken-unsaferegister(system-action((system-object))-system-object)")]
	[Extension]
	[NullableContext(2)]
	public static CancellationTokenRegistration UnsafeRegister(CancellationToken target, Action<Object> callback, object state) { }

	[AsyncStateMachine(typeof(<WaitAsync>d__92`1))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1.waitasync#system-threading-tasks-task-1-waitasync(system-timespan-system-threading-cancellationtoken)")]
	[Extension]
	public static Task<TResult> WaitAsync(Task<TResult> target, TimeSpan timeout, CancellationToken cancellationToken) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1.waitasync#system-threading-tasks-task-1-waitasync(system-timespan)")]
	[Extension]
	public static Task<TResult> WaitAsync(Task<TResult> target, TimeSpan timeout) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<TResult> WaitAsync(Task<TResult> target, CancellationToken cancellationToken) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync(system-timespan-system-threading-cancellationtoken)")]
	[Extension]
	public static Task WaitAsync(Task target, TimeSpan timeout, CancellationToken cancellationToken) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync(system-timespan)")]
	[Extension]
	public static Task WaitAsync(Task target, TimeSpan timeout) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task WaitAsync(Task target, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<WaitForExitAsync>d__69))]
	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.waitforexitasync")]
	[Extension]
	public static Task WaitForExitAsync(Process target, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textwriter.write#system-io-textwriter-write(system-readonlyspan((system-char)))")]
	[Extension]
	public static void Write(TextWriter target, ReadOnlySpan<Char> buffer) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.writeasync#system-io-stream-writeasync(system-readonlymemory((system-byte))-system-threading-cancellationtoken)")]
	[Extension]
	public static ValueTask WriteAsync(Stream target, ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textwriter.writeasync#system-io-textwriter-writeasync(system-readonlymemory((system-char))-system-threading-cancellationtoken)")]
	[Extension]
	public static ValueTask WriteAsync(TextWriter target, ReadOnlyMemory<Char> buffer, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textwriter.writeline#system-io-textwriter-writeline(system-readonlyspan((system-char)))")]
	[Extension]
	public static void WriteLine(TextWriter target, ReadOnlySpan<Char> buffer) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.textwriter.writelineasync#system-io-textwriter-writelineasync(system-readonlymemory((system-char))-system-threading-cancellationtoken)")]
	[Extension]
	public static ValueTask WriteLineAsync(TextWriter target, ReadOnlyMemory<Char> buffer, CancellationToken cancellationToken = null) { }

	[Extension]
	[NullableContext(1)]
	public static void WriteRawValue(Utf8JsonWriter writer, Byte[] utf8Json) { }

}

