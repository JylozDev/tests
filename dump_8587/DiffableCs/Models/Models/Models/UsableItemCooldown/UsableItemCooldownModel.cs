namespace Models.Models.UsableItemCooldown;

[DefaultMember("Item")]
public class UsableItemCooldownModel
{
	private readonly Dictionary<UsableItemTypeDescription, IPrimitiveModel`1<Int64>> _models; //Field offset: 0x10

	public IPrimitiveModel<Int64> Item
	{
		 get { } //Length: 83
	}

	public UsableItemCooldownModel(ReferenceMapData<UsableItemTypeDescription, IPrimitiveData`1<Int64>> data) { }

	public bool CheckOnCooldown(UsableItemTypeDescription description, long now) { }

	public IPrimitiveModel<Int64> get_Item(UsableItemTypeDescription description) { }

}

