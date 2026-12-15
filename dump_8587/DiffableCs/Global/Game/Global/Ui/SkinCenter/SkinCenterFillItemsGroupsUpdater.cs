namespace Game.Global.UI.SkinCenter;

public class SkinCenterFillItemsGroupsUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly SkinCenterContextsModel _contextsModel; //Field offset: 0x18
	private readonly ScrollWithStickyHeadersView _scrollWithStickyHeadersView; //Field offset: 0x20
	private readonly IComponentInstantiateContent<SkinCenterItemView> _itemContent; //Field offset: 0x28
	private readonly Dictionary<GridWithStickyHeaderView, List`1<IDisposableContent`1<SkinCenterItemView>>> _contents; //Field offset: 0x30

	public SkinCenterFillItemsGroupsUpdater(SkinCenterSceneModel skinCenterSceneModel, SkinCenterContextsModel contextsModel, ScrollWithStickyHeadersView scrollWithStickyHeadersView, IComponentInstantiateContent<SkinCenterItemView> itemContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

