namespace Game.ScreenContent;

public class StartGameLoadedContent : IListLoadedContent
{
	[CompilerGenerated]
	private sealed class <List>d__5 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public StartGameLoadedContent <>4__this; //Field offset: 0x28
		private IEnumerator<ILoadedContent> <>7__wrap1; //Field offset: 0x30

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
		public <List>d__5(int <>1__state) { }

		private void <>m__Finally1() { }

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

	private readonly BattleScreenLoadedContent _battleScreenLoadedContent; //Field offset: 0x10
	private readonly BattleScreenContent _battleContent; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly StartGameScreenContent _startGameScreenContent; //Field offset: 0x28

	public StartGameLoadedContent(BattleScreenLoadedContent battleScreenLoadedContent, BattleScreenContent battleContent, GlobalModel globalModel, StartGameScreenContent startGameScreenContent) { }

	[IteratorStateMachine(typeof(<List>d__5))]
	public override IEnumerable<ILoadedContent> List() { }

}

