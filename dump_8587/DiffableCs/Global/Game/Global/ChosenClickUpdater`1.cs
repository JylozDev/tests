namespace Game.Global;

public class ChosenClickUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public TTab tabId; //Field offset: 0x0
		public ChosenClickUpdater<TTab> <>4__this; //Field offset: 0x0

		public <>c__DisplayClass6_0() { }

		internal void <Init>b__1() { }

	}

	private readonly EqualityComparer<TTab> _comparer; //Field offset: 0x0
	private readonly List<IUpdater> _updaters; //Field offset: 0x0
	private TabData<TTab> _currentTab; //Field offset: 0x0
	private List<ChosenTabView`1<TTab>> _tabsViews; //Field offset: 0x0
	private Action _playSoundAction; //Field offset: 0x0
	private TTab _lastValue; //Field offset: 0x0

	public ChosenClickUpdater`1() { }

	[CompilerGenerated]
	private void <Init>g__ClickTab|6_0(TTab tab) { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ChosenClickUpdater<TTab> Init(TabData<TTab> currentTab, List<ChosenTabView`1<TTab>> tabsViews, Action playSoundAction) { }

	protected virtual void OnUpdate() { }

	private void SetTabActive() { }

}

