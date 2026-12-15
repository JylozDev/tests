namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal abstract class ScopeObserver : IScopeObserver
{
	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly string _name; //Field offset: 0x18

	public ScopeObserver(string name, SentryOptions options) { }

	public override void AddAttachment(SentryAttachment attachment) { }

	public abstract void AddAttachmentImpl(SentryAttachment attachment) { }

	public override void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public abstract void AddBreadcrumbImpl(Breadcrumb breadcrumb) { }

	public override void ClearAttachments() { }

	public abstract void ClearAttachmentsImpl() { }

	public override void SetExtra(string key, object value) { }

	public abstract void SetExtraImpl(string key, string value) { }

	public override void SetTag(string key, string value) { }

	public abstract void SetTagImpl(string key, string value) { }

	public override void SetTrace(SentryId traceId, SpanId parentSpanId) { }

	public abstract void SetTraceImpl(SentryId traceId, SpanId parentSpanId) { }

	[NullableContext(2)]
	public override void SetUser(SentryUser user) { }

	public abstract void SetUserImpl(SentryUser user) { }

	public override void UnsetTag(string key) { }

	public abstract void UnsetTagImpl(string key) { }

	public abstract void UnsetUserImpl() { }

}

