namespace Models.Models.Mail;

public class MailAttachmentSkinsModel : IEnumerable<T>, IEnumerable
{
	private readonly SetData<T> _data; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 42
	}

	public MailAttachmentSkinsModel`1(SetData<T> data) { }

	public int get_Count() { }

	public Enumerator<T> GetEnumerator() { }

	public void Set(HashSet<T> skins) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

