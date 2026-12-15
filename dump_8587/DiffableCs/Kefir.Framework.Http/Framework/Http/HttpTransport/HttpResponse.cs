namespace Framework.Http.HttpTransport;

[Nullable(0)]
[NullableContext(1)]
public class HttpResponse : IEquatable<HttpResponse>
{
	[CompilerGenerated]
	private readonly int <StatusCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Byte[] <Data>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IHttpHeaders <Headers>k__BackingField; //Field offset: 0x20

	public Byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public IHttpHeaders Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public HttpResponse(int StatusCode, Byte[] Data, IHttpHeaders Headers) { }

	[CompilerGenerated]
	protected HttpResponse(HttpResponse original) { }

	[CompilerGenerated]
	public override HttpResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int StatusCode, out Byte[] Data, out IHttpHeaders Headers) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(HttpResponse other) { }

	[CompilerGenerated]
	public Byte[] get_Data() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public IHttpHeaders get_Headers() { }

	[CompilerGenerated]
	public int get_StatusCode() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(HttpResponse left, HttpResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(HttpResponse left, HttpResponse right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Data(Byte[] value) { }

	[CompilerGenerated]
	public void set_Headers(IHttpHeaders value) { }

	[CompilerGenerated]
	public void set_StatusCode(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

