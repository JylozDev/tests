namespace Models.ClientNotification.ClientNotificationData;

public class LootInfoClientNotificationData : CompositeData, IPrimitiveData<LootInfo>, IData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LootInfoItemData> <>9__1_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Amount", "IsLost"})]
		public static Func<LootInfoItemData, ValueTuple`3<InventoryItemDescription, Int32, Boolean>> <>9__3_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal LootInfoItemData <.ctor>b__1_0() { }

		internal ValueTuple<InventoryItemDescription, Int32, Boolean> <get_Value>b__3_0(LootInfoItemData item) { }

	}

	private readonly ListData<LootInfoItemData> _items; //Field offset: 0x20

	public override LootInfo Value
	{
		 get { } //Length: 348
		 set { } //Length: 758
	}

	public LootInfoClientNotificationData() { }

	public override LootInfo get_Value() { }

	public override void set_Value(LootInfo value) { }

}

