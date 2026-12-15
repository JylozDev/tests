namespace Game.Battle.EntityModel.CollectionTable;

public class CollectionTableViewDescriptions : ViewDescriptions<CollectionTableDescription, CollectionTableViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private GroupsOrderList <GroupsOrder>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CollectionTableUpgradeSlotViewDescriptions <UpgradeSlotViewDescriptions>k__BackingField; //Field offset: 0x38

	public private GroupsOrderList GroupsOrder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CollectionTableUpgradeSlotViewDescriptions UpgradeSlotViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CollectionTableViewDescriptions() { }

	[CompilerGenerated]
	public GroupsOrderList get_GroupsOrder() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public CollectionTableUpgradeSlotViewDescriptions get_UpgradeSlotViewDescriptions() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_GroupsOrder(GroupsOrderList value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UpgradeSlotViewDescriptions(CollectionTableUpgradeSlotViewDescriptions value) { }

}

