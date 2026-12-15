namespace Models.Models.Mail;

public class MailboxModel : IEnumerable<MailModel>, IEnumerable
{
	private readonly IPrimitiveData<Int32> _indexData; //Field offset: 0x10
	private readonly IDictionaryData<Int32, MailData> _mailsData; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _lastChangeTs; //Field offset: 0x20
	private readonly Dictionary<Int32, MailModel> _mailsByKey; //Field offset: 0x28
	private readonly List<Int32> _toRemove; //Field offset: 0x30

	public int Count
	{
		 get { } //Length: 68
	}

	public long LastChangeTs
	{
		 get { } //Length: 70
	}

	public MailboxModel(MailboxData data, IPrimitiveData<Int64> lastChangeTs) { }

	public void Add(MailDescription description, long now, MailAttachments attachments) { }

	public void Clear(long now) { }

	public int get_Count() { }

	public long get_LastChangeTs() { }

	public Enumerator<Int32, MailModel> GetEnumerator() { }

	public void Remove(int key, long now) { }

	private override IEnumerator<MailModel> System.Collections.Generic.IEnumerable<Models.Models.Mail.MailModel>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGet(int id, out MailModel mailModel) { }

	public void UpdateModelsAfterDataUpdate() { }

}

