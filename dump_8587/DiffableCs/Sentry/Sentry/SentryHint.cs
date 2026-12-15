namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryHint
{
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly List<SentryAttachment> _attachments; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 2})]
	private Dictionary<String, Object> _items; //Field offset: 0x20

	public ICollection<SentryAttachment> Attachments
	{
		 get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public IDictionary<String, Object> Items
	{
		 get { } //Length: 123
	}

	public SentryHint() { }

	[NullableContext(2)]
	internal SentryHint(SentryOptions options) { }

	public SentryHint(string key, object value) { }

	public void AddAttachment(string filePath, AttachmentType type = 0, string contentType = null) { }

	public void AddAttachment(Byte[] data, string fileName, AttachmentType type = 0, string contentType = null) { }

	internal void AddAttachmentsFromScope(Scope scope) { }

	public ICollection<SentryAttachment> get_Attachments() { }

	public IDictionary<String, Object> get_Items() { }

	public static SentryHint WithAttachments(SentryAttachment[] attachments) { }

	public static SentryHint WithAttachments(IEnumerable<SentryAttachment> attachments) { }

}

