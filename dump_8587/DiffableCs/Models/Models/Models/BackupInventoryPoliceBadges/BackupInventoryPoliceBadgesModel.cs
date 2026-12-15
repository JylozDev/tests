namespace Models.Models.BackupInventoryPoliceBadges;

[DefaultMember("Item")]
public class BackupInventoryPoliceBadgesModel
{
	private readonly Dictionary<PoliceBadgeDescription, IPrimitiveModel`1<Int32>> _models; //Field offset: 0x10

	public IPrimitiveModel<Int32> Item
	{
		 get { } //Length: 83
	}

	public BackupInventoryPoliceBadgesModel(IReferenceMapData<PoliceBadgeDescription, IPrimitiveData`1<Int32>> policeBadgesData) { }

	public IPrimitiveModel<Int32> get_Item(PoliceBadgeDescription description) { }

	public void Reset() { }

	public void UpdateValuesByInventory(IInventoryModel inventoryModel) { }

}

