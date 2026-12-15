namespace Models.ClientNotification.ClientNotificationData;

public class InventoryItemUsedClientNotificationData : CompositeData, IPrimitiveData<InventoryItemUsed>, IData
{
	private readonly IPrimitiveData<InventoryItemDescription> _item; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x28

	public override InventoryItemUsed Value
	{
		 get { } //Length: 178
		 set { } //Length: 161
	}

	public InventoryItemUsedClientNotificationData() { }

	public override InventoryItemUsed get_Value() { }

	public override void set_Value(InventoryItemUsed value) { }

}

