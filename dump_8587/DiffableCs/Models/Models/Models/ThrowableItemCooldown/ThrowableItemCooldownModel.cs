namespace Models.Models.ThrowableItemCooldown;

[DefaultMember("Item")]
public class ThrowableItemCooldownModel
{
	private readonly Dictionary<ThrowableItemTypeDescription, IPrimitiveModel`1<Int64>> _models; //Field offset: 0x10

	public IPrimitiveModel<Int64> Item
	{
		 get { } //Length: 83
	}

	public ThrowableItemCooldownModel(ReferenceMapData<ThrowableItemTypeDescription, IPrimitiveData`1<Int64>> data) { }

	public bool CheckOnCooldown(ThrowableItemTypeDescription description, long now) { }

	public IPrimitiveModel<Int64> get_Item(ThrowableItemTypeDescription description) { }

}

