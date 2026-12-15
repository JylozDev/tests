namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class WebBackgroundWorker : IBackgroundWorker
{
	[CompilerGenerated]
	private sealed class <SendAndTrack>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public WebBackgroundWorker <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Envelope envelope; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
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
		public <SendAndTrack>d__5(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly SentryMonoBehaviour _behaviour; //Field offset: 0x10
	private readonly UnityWebRequestTransport _transport; //Field offset: 0x18
	private int _pendingItems; //Field offset: 0x20

	public override int QueuedItems
	{
		 get { } //Length: 4
	}

	public WebBackgroundWorker(SentryUnityOptions options, SentryMonoBehaviour behaviour) { }

	public override bool EnqueueEnvelope(Envelope envelope) { }

	public override Task FlushAsync(TimeSpan timeout) { }

	public override int get_QueuedItems() { }

	[IteratorStateMachine(typeof(<SendAndTrack>d__5))]
	private IEnumerator SendAndTrack(Envelope envelope) { }

}

