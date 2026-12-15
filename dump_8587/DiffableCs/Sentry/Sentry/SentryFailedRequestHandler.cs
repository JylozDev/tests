namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal abstract class SentryFailedRequestHandler : ISentryFailedRequestHandler
{
	[CompilerGenerated]
	private readonly IHub <Hub>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SentryOptions <Options>k__BackingField; //Field offset: 0x18

	protected IHub Hub
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected SentryOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal SentryFailedRequestHandler(IHub hub, SentryOptions options) { }

	protected private abstract void DoEnsureSuccessfulResponse(HttpRequestMessage request, HttpResponseMessage response) { }

	[CompilerGenerated]
	protected IHub get_Hub() { }

	[CompilerGenerated]
	protected SentryOptions get_Options() { }

	public override void HandleResponse(HttpResponseMessage response) { }

}

