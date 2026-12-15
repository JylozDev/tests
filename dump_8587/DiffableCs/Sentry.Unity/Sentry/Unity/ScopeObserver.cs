namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public abstract class ScopeObserver : IScopeObserver
{
	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly string _name; //Field offset: 0x18

	public ScopeObserver(string name, SentryOptions options) { }

	public override void AddAttachment(SentryAttachment attachment) { }

	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public abstract void AddBreadcrumbImpl(Breadcrumb breadcrumb) { }

	public abstract void AddByteAttachmentImpl(Byte[] data, string fileName, string contentType) { }

	public abstract void AddFileAttachmentImpl(string filePath, string fileName, string contentType) { }

	public override void ClearAttachments() { }

	public abstract void ClearAttachmentsImpl() { }

	public override void SetExtra(string key, object value) { }

	public abstract void SetExtraImpl(string key, string value) { }

	public override void SetTag(string key, string value) { }

	public abstract void SetTagImpl(string key, string value) { }

	public override void SetTrace(SentryId traceId, SpanId spanId) { }

	public abstract void SetTraceImpl(SentryId traceId, SpanId spanId) { }

	[NullableContext(2)]
	public override void SetUser(SentryUser user) { }

	public abstract void SetUserImpl(SentryUser user) { }

	public override void UnsetTag(string key) { }

	public abstract void UnsetTagImpl(string key) { }

	public abstract void UnsetUserImpl() { }

}

