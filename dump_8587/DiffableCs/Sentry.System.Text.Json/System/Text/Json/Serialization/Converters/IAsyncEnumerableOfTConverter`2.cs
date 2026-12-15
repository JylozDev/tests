namespace System.Text.Json.Serialization.Converters;

internal sealed class IAsyncEnumerableOfTConverter : JsonCollectionConverter<TAsyncEnumerable, TElement>
{
	private sealed class BufferedAsyncEnumerable : IAsyncEnumerable<TElement>
	{
		[CompilerGenerated]
		private sealed class <GetAsyncEnumerator>d__1 : IAsyncEnumerator<TElement>, IAsyncDisposable, IValueTaskSource<Boolean>, IValueTaskSource, IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncIteratorMethodBuilder <>t__builder; //Field offset: 0x0
			public ManualResetValueTaskSourceCore<Boolean> <>v__promiseOfValueOrEnd; //Field offset: 0x0
			private TElement <>2__current; //Field offset: 0x0
			private bool <>w__disposeMode; //Field offset: 0x0
			public BufferedAsyncEnumerable<TAsyncEnumerable, TElement> <>4__this; //Field offset: 0x0
			private Enumerator<TElement> <>7__wrap1; //Field offset: 0x0

			private override TElement System.Collections.Generic.IAsyncEnumerator<TElement>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 172
			}

			[DebuggerHidden]
			public <GetAsyncEnumerator>d__1(int <>1__state) { }

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

			[DebuggerHidden]
			private override TElement System.Collections.Generic.IAsyncEnumerator<TElement>.get_Current() { }

			[DebuggerHidden]
			private override ValueTask<Boolean> System.Collections.Generic.IAsyncEnumerator<TElement>.MoveNextAsync() { }

			[DebuggerHidden]
			private override ValueTask System.IAsyncDisposable.DisposeAsync() { }

			[DebuggerHidden]
			private override void System.Threading.Tasks.Sources.IValueTaskSource.GetResult(short token) { }

			[DebuggerHidden]
			private override ValueTaskSourceStatus System.Threading.Tasks.Sources.IValueTaskSource.GetStatus(short token) { }

			[DebuggerHidden]
			private override void System.Threading.Tasks.Sources.IValueTaskSource.OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

			[DebuggerHidden]
			private override bool System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.GetResult(short token) { }

			[DebuggerHidden]
			private override ValueTaskSourceStatus System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.GetStatus(short token) { }

			[DebuggerHidden]
			private override void System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

		}

		public readonly List<TElement> _buffer; //Field offset: 0x0

		public BufferedAsyncEnumerable() { }

		[AsyncIteratorStateMachine(typeof(<GetAsyncEnumerator>d__1))]
		public override IAsyncEnumerator<TElement> GetAsyncEnumerator(CancellationToken _) { }

	}


	internal virtual bool SupportsCreateObjectDelegate
	{
		internal get { } //Length: 3
	}

	public IAsyncEnumerableOfTConverter`2() { }

	protected virtual void Add(in TElement value, ref ReadStack state) { }

	protected virtual void CreateCollection(ref Utf8JsonReader reader, ref ReadStack state, JsonSerializerOptions options) { }

	internal virtual bool get_SupportsCreateObjectDelegate() { }

	internal virtual bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, ref ReadStack state, out TAsyncEnumerable value) { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, TAsyncEnumerable value, JsonSerializerOptions options, ref WriteStack state) { }

	protected virtual bool OnWriteResume(Utf8JsonWriter writer, TAsyncEnumerable value, JsonSerializerOptions options, ref WriteStack state) { }

}

