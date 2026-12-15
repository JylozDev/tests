namespace Game.Battle.VendorTree;

public class VendorTreeNodesViewUpdater : IUpdater
{
	private readonly VendorTreeNodesModel _model; //Field offset: 0x10
	private readonly VendorTreeViewContext _viewContext; //Field offset: 0x18
	private readonly VendorTreeNodeViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly VendorTreeSettingsViewDescription _settingsViewDescription; //Field offset: 0x28
	private readonly VendorTreeView _treeView; //Field offset: 0x30
	private readonly RectTransform _dialogContainer; //Field offset: 0x38
	private bool _needResort; //Field offset: 0x40

	public VendorTreeNodesViewUpdater(VendorTreeNodesModel model, VendorTreeViewContext viewContext, VendorTreeNodeViewDescriptions viewDescriptions, VendorTreeSettingsViewDescription settingsViewDescription, VendorTreeView treeView, RectTransform dialogContainer, IRegisterDisposable disposable) { }

	private void OnBecomeDirty() { }

	public override void Update() { }

	private void UpdateBusView(IDisposableContent<VendorTreeBusEdgeView> busContent, IReadOnlyList<VendorTreeNodeModel> children, RectTransform parentTransform, bool isTop) { }

	private void UpdateViews() { }

}

