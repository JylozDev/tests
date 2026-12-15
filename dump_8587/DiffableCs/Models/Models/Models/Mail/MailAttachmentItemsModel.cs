namespace Models.Models.Mail;

public class MailAttachmentItemsModel
{
	private readonly IListData<MailAttachmentItemData> _data; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 70
	}

	public MailAttachmentItemsModel(IListData<MailAttachmentItemData> data) { }

	public void Claim(int index, int amount) { }

	public int get_Count() { }

	public int GetAmount(int index) { }

	public int GetClaimedAmount(int index) { }

	public InventoryItemDescription GetItem(int index) { }

	public bool IsClaimed(int index) { }

	public void Set(List<ValueTuple`2<InventoryItemDescription, Int32>> items) { }

}

