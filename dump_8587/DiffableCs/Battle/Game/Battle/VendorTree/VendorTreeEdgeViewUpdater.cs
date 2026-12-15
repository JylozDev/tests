namespace Game.Battle.VendorTree;

public class VendorTreeEdgeViewUpdater : IUpdater
{
	private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes; //Field offset: 0x10
	private readonly VendorTreeNodeDescription _parentNodeDescription; //Field offset: 0x18
	private readonly VendorTreeBaseEdgeView _view; //Field offset: 0x20
	private readonly VendorTreeView _vendorTreeView; //Field offset: 0x28
	private Transform _parent; //Field offset: 0x30

	public VendorTreeEdgeViewUpdater(UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, VendorTreeNodeDescription parentNodeDescription, VendorTreeBaseEdgeView view, VendorTreeView vendorTreeView) { }

	public override void Update() { }

}

