namespace Game.ScreenContent;

public class GlobalScreenLoadedContent : IListLoadedContent
{
	[CompilerGenerated]
	private sealed class <List>d__3 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public GlobalScreenLoadedContent <>4__this; //Field offset: 0x28
		private Enumerator<TattooUnlockInfoViewDescription> <>7__wrap1; //Field offset: 0x30
		private IEnumerator<ILoadedContent> <>7__wrap2; //Field offset: 0x48
		private Enumerator<TattooViewDescription> <>7__wrap3; //Field offset: 0x50

		private override ILoadedContent System.Collections.Generic.IEnumerator<Content.ContentWrappers.ILoadedContent>.Current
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
		public <List>d__3(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ILoadedContent> System.Collections.Generic.IEnumerable<Content.ContentWrappers.ILoadedContent>.GetEnumerator() { }

		[DebuggerHidden]
		private override ILoadedContent System.Collections.Generic.IEnumerator<Content.ContentWrappers.ILoadedContent>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly GlobalScreenContent _content; //Field offset: 0x10
	private DeviceModel _deviceModel; //Field offset: 0x18

	public GlobalScreenLoadedContent(DeviceModel deviceModel, GlobalScreenContent content) { }

	[IteratorStateMachine(typeof(<List>d__3))]
	public override IEnumerable<ILoadedContent> List() { }

}

