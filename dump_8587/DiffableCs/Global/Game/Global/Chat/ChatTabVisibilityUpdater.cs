namespace Game.Global.Chat;

public class ChatTabVisibilityUpdater : IUpdater
{
	private readonly List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> _tabViews; //Field offset: 0x10

	public ChatTabVisibilityUpdater(List<ValueTuple`3<TabView`1<Unit>, ChatTab, IText>> tabViews) { }

	public override void Update() { }

}

