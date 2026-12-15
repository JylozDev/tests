namespace Game.Battle.VendorTree.Models;

public class VendorTreeViewContext
{
	[CompilerGenerated]
	private readonly Dictionary<String, RectTransform> <CustomNodesChildrenContainers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<VendorTreeNodeDescription, IDisposableContent`1<VendorTreeItemView>> <NodeContents>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"child", "parent"})]
	private readonly Dictionary<ValueTuple`2<VendorTreeNodeModel, VendorTreeNodeModel>, IDisposableContent`1<VendorTreeEdgeView>> <EdgeContents>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeEdgeView>> <RootEdgeContents>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeBusEdgeView>> <BusEdgeContents>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeBusEdgeView>> <RootBusEdgeContents>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"children", "content"})]
	private readonly Dictionary<RectTransform, ValueTuple`2<List`1<VendorTreeNodeModel>, IDisposableContent`1<VendorTreeBusEdgeView>>> <CustomBusEdgeContents>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ClickableItemsModel<VendorTreeNodeDescription> <ClickableItemsModel>k__BackingField; //Field offset: 0x48

	public Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeBusEdgeView>> BusEdgeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClickableItemsModel<VendorTreeNodeDescription> ClickableItemsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"children", "content"})]
	public Dictionary<RectTransform, ValueTuple`2<List`1<VendorTreeNodeModel>, IDisposableContent`1<VendorTreeBusEdgeView>>> CustomBusEdgeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<String, RectTransform> CustomNodesChildrenContainers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"child", "parent"})]
	public Dictionary<ValueTuple`2<VendorTreeNodeModel, VendorTreeNodeModel>, IDisposableContent`1<VendorTreeEdgeView>> EdgeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<VendorTreeNodeDescription, IDisposableContent`1<VendorTreeItemView>> NodeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeBusEdgeView>> RootBusEdgeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeEdgeView>> RootEdgeContents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeViewContext() { }

	[CompilerGenerated]
	public Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeBusEdgeView>> get_BusEdgeContents() { }

	[CompilerGenerated]
	public ClickableItemsModel<VendorTreeNodeDescription> get_ClickableItemsModel() { }

	[CompilerGenerated]
	public Dictionary<RectTransform, ValueTuple`2<List`1<VendorTreeNodeModel>, IDisposableContent`1<VendorTreeBusEdgeView>>> get_CustomBusEdgeContents() { }

	[CompilerGenerated]
	public Dictionary<String, RectTransform> get_CustomNodesChildrenContainers() { }

	[CompilerGenerated]
	public Dictionary<ValueTuple`2<VendorTreeNodeModel, VendorTreeNodeModel>, IDisposableContent`1<VendorTreeEdgeView>> get_EdgeContents() { }

	[CompilerGenerated]
	public Dictionary<VendorTreeNodeDescription, IDisposableContent`1<VendorTreeItemView>> get_NodeContents() { }

	[CompilerGenerated]
	public Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeBusEdgeView>> get_RootBusEdgeContents() { }

	[CompilerGenerated]
	public Dictionary<VendorTreeNodeModel, IDisposableContent`1<VendorTreeEdgeView>> get_RootEdgeContents() { }

}

