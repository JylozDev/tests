namespace Game.Battle.VendorTree.Models;

public class VendorTreeDialogModel : ScreenModel
{
	private Dictionary<InventoryItemDescription, Int32> _lockedNodesPriceItemsCount; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<InventoryItemDescription, Int32> <LockedNodesPriceItemsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private RealmVersion <RealmVersion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private VendorTreeNodeDescription <SelectedNode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly DirtyCashModel <DirtyCashModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsUnlockAvailable>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsLockedByRaid>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	private bool <NeedLoadItems>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private VendorTreeNodesModel <NodesModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TooltipModel <TooltipModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly MapModel <MapModel>k__BackingField; //Field offset: 0x58

	public DirtyCashModel DirtyCashModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsLockedByRaid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsUnlockAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private Dictionary<InventoryItemDescription, Int32> LockedNodesPriceItemsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MapModel MapModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool NeedLoadItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public VendorTreeNodesModel NodesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealmVersion RealmVersion
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public VendorTreeNodeDescription SelectedNode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TooltipModel TooltipModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VendorTreeDialogModel() { }

	[CompilerGenerated]
	public DirtyCashModel get_DirtyCashModel() { }

	[CompilerGenerated]
	public bool get_IsLockedByRaid() { }

	[CompilerGenerated]
	public bool get_IsUnlockAvailable() { }

	[CompilerGenerated]
	public Dictionary<InventoryItemDescription, Int32> get_LockedNodesPriceItemsCount() { }

	[CompilerGenerated]
	public MapModel get_MapModel() { }

	[CompilerGenerated]
	public bool get_NeedLoadItems() { }

	[CompilerGenerated]
	public VendorTreeNodesModel get_NodesModel() { }

	[CompilerGenerated]
	public RealmVersion get_RealmVersion() { }

	[CompilerGenerated]
	public VendorTreeNodeDescription get_SelectedNode() { }

	[CompilerGenerated]
	public TooltipModel get_TooltipModel() { }

	public void Open(VendorTreeNodeDescription selectedNode) { }

	public void Open() { }

	[CompilerGenerated]
	public void set_IsLockedByRaid(bool value) { }

	[CompilerGenerated]
	public void set_IsUnlockAvailable(bool value) { }

	[CompilerGenerated]
	private void set_LockedNodesPriceItemsCount(Dictionary<InventoryItemDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_NeedLoadItems(bool value) { }

	[CompilerGenerated]
	public void set_NodesModel(VendorTreeNodesModel value) { }

	[CompilerGenerated]
	public void set_RealmVersion(RealmVersion value) { }

	[CompilerGenerated]
	public void set_SelectedNode(VendorTreeNodeDescription value) { }

	public void SetLockedNodesPriceItemsCount(Dictionary<InventoryItemDescription, Int32> items) { }

	public void SetLockedNodesPriceItemsCount(Dictionary<InventoryItemDescription, Int32> items) { }

}

