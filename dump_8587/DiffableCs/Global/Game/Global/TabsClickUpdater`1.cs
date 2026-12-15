namespace Game.Global;

[Obsolete("Переходим на ChosenClickUpdater и ChosenTabView")]
public class TabsClickUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public TTab tabId; //Field offset: 0x0
		public TabsClickUpdater<TTab> <>4__this; //Field offset: 0x0

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__1() { }

	}

	private readonly TabData<TTab> _currentTab; //Field offset: 0x0
	private readonly List<TabView`1<TTab>> _tabsViews; //Field offset: 0x0
	private readonly Action _playSoundAction; //Field offset: 0x0
	private readonly IUpdater _updater; //Field offset: 0x0
	private readonly EqualityComparer<TTab> _comparer; //Field offset: 0x0
	private TTab _lastValue; //Field offset: 0x0

	public TabsClickUpdater`1(TabData<TTab> currentTab, List<TabView`1<TTab>> tabsViews, Action playSoundAction) { }

	[CompilerGenerated]
	private void <.ctor>g__ClickTab|6_0(TTab tab) { }

	private void SetTabActive() { }

	public override void Update() { }

}

