namespace Sentry.Unity.Native;

[Nullable(0)]
[NullableContext(1)]
public class NativeScopeObserver : ScopeObserver
{

	public NativeScopeObserver(SentryOptions options) { }

	public virtual void AddBreadcrumbImpl(Breadcrumb breadcrumb) { }

	public virtual void AddByteAttachmentImpl(Byte[] data, string fileName, string contentType) { }

	public virtual void AddFileAttachmentImpl(string filePath, string fileName, string contentType) { }

	public virtual void ClearAttachmentsImpl() { }

	private static string GetTimestamp(DateTimeOffset timestamp) { }

	public virtual void SetExtraImpl(string key, string value) { }

	public virtual void SetTagImpl(string key, string value) { }

	public virtual void SetTraceImpl(SentryId traceId, SpanId spanId) { }

	public virtual void SetUserImpl(SentryUser user) { }

	public virtual void UnsetTagImpl(string key) { }

	public virtual void UnsetUserImpl() { }

}

