namespace ClientCore.Http;

public abstract class HttpFail : IEquatable<HttpFail>
{
	internal sealed class NoResponse : HttpFail, IEquatable<NoResponse>
	{
		[CompilerGenerated]
		private readonly string <Message>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Message
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public NoResponse(string Url, string Message) { }

		[CompilerGenerated]
		private NoResponse(NoResponse original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual HttpFail <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Url, out string Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(HttpFail other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(NoResponse other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Message() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(NoResponse left, NoResponse right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(NoResponse left, NoResponse right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Message(string value) { }

		public virtual string ToString() { }

	}

	internal sealed class UnexpectedStatus : HttpFail, IEquatable<UnexpectedStatus>
	{
		[CompilerGenerated]
		private readonly int <StatusCode>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <Content>k__BackingField; //Field offset: 0x20

		public string Content
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public int StatusCode
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public UnexpectedStatus(string Url, int StatusCode, string Content) { }

		[CompilerGenerated]
		private UnexpectedStatus(UnexpectedStatus original) { }

		public UnexpectedStatus(string url, HttpResponse response) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual HttpFail <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Url, out int StatusCode, out string Content) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(HttpFail other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(UnexpectedStatus other) { }

		[CompilerGenerated]
		public string get_Content() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_StatusCode() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(UnexpectedStatus left, UnexpectedStatus right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(UnexpectedStatus left, UnexpectedStatus right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Content(string value) { }

		[CompilerGenerated]
		public void set_StatusCode(int value) { }

		public virtual string ToString() { }

	}

	private const int _maxContentBytes = 512; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Url>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected HttpFail(string Url) { }

	[CompilerGenerated]
	protected HttpFail(HttpFail original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract HttpFail <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Url) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(HttpFail other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Url() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(HttpFail left, HttpFail right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(HttpFail left, HttpFail right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	private static string ReadContent(Byte[] data) { }

	[CompilerGenerated]
	public void set_Url(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

