namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public sealed class SentryFeedback : ISentryJsonSerializable, ICloneable<SentryFeedback>
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryId> <0>__FromJson; //Field offset: 0x0

	}

	[Nullable(1)]
	internal const string Type = "feedback"; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(1)]
	private string <Message>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <ContactEmail>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <ReplayId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Url>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<SentryId> <AssociatedEventId>k__BackingField; //Field offset: 0x38

	public Nullable<SentryId> AssociatedEventId
	{
		[CompilerGenerated]
		 get { } //Length: 17
		[CompilerGenerated]
		 set { } //Length: 14
	}

	public string ContactEmail
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(1)]
	public string Message
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string ReplayId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SentryFeedback(string message, string contactEmail = null, string name = null, string replayId = null, string url = null, Nullable<SentryId> associatedEventId = null) { }

	[NullableContext(1)]
	internal SentryFeedback Clone() { }

	[NullableContext(1)]
	public static SentryFeedback FromJson(JsonElement json) { }

	[CompilerGenerated]
	public Nullable<SentryId> get_AssociatedEventId() { }

	[CompilerGenerated]
	public string get_ContactEmail() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_Message() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_ReplayId() { }

	[CompilerGenerated]
	public string get_Url() { }

	[NullableContext(1)]
	private override SentryFeedback Sentry.Internal.ICloneable<Sentry.SentryFeedback>.Clone() { }

	[CompilerGenerated]
	public void set_AssociatedEventId(Nullable<SentryId> value) { }

	[CompilerGenerated]
	public void set_ContactEmail(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_Message(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_ReplayId(string value) { }

	[CompilerGenerated]
	public void set_Url(string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

