namespace Models.Utils.Extensions;

[Extension]
public static class MailAttachmentsDataExtension
{

	private static void AddValuesToSet(ISetData<T> setData, HashSet<T> values) { }

	[Extension]
	public static void Set(MailAttachmentsData data, MailAttachments attachments) { }

	private static List<ValueTuple`2<InventoryItemDescription, Int32>> ToItemsList(IListData<ItemToSendData> items) { }

	[Extension]
	public static MailAttachments ToMailAttachments(MailAttachmentsData data) { }

	private static HashSet<T> ToSet(ISetData<T> setData) { }

}

