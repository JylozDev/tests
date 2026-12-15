namespace Models.Data.Mail;

public class MailAttachmentItemData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<InventoryItemDescription> <Item>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Amount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClaimedAmount>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Int32> Amount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> ClaimedAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<InventoryItemDescription> Item
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailAttachmentItemData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Amount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClaimedAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<InventoryItemDescription> get_Item() { }

}

