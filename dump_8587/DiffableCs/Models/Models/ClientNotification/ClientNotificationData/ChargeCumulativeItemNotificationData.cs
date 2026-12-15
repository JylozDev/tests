namespace Models.ClientNotification.ClientNotificationData;

public class ChargeCumulativeItemNotificationData : CompositeData, IPrimitiveData<ChargeCumulativeItems>, IData
{
	private readonly IPrimitiveData<InventoryItemDescription> _item; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _earnedPoints; //Field offset: 0x28
	private readonly IPrimitiveData<Boolean> _isCharged; //Field offset: 0x30

	public override ChargeCumulativeItems Value
	{
		 get { } //Length: 240
		 set { } //Length: 216
	}

	public ChargeCumulativeItemNotificationData() { }

	public override ChargeCumulativeItems get_Value() { }

	public override void set_Value(ChargeCumulativeItems value) { }

}

