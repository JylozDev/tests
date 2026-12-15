namespace Game.Global.SkinCenter;

public class SkinCenterSpriteAtlasContent : IListLoadedContent, IEnumerable<ILoadedContent>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <List>d__2 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public SkinCenterSpriteAtlasContent <>4__this; //Field offset: 0x28
		private CustomizerViewDescription <customizer>5__2; //Field offset: 0x30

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
		public <List>d__2(int <>1__state) { }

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

	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x10

	public SkinCenterSpriteAtlasContent(GlobalScreenContent globalScreenContent) { }

	public override IEnumerator<ILoadedContent> GetEnumerator() { }

	[IteratorStateMachine(typeof(<List>d__2))]
	public override IEnumerable<ILoadedContent> List() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

