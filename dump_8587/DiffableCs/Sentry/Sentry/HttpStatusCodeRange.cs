namespace Sentry;

[IsReadOnly]
public struct HttpStatusCodeRange : IEquatable<HttpStatusCodeRange>
{
	[CompilerGenerated]
	private readonly int <Start>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <End>k__BackingField; //Field offset: 0x4

	public int End
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Start
	{
		[CompilerGenerated]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public HttpStatusCodeRange(int statusCode) { }

	public HttpStatusCodeRange(int start, int end) { }

	public bool Contains(HttpStatusCode statusCode) { }

	public bool Contains(int statusCode) { }

	[CompilerGenerated]
	public override bool Equals(HttpStatusCodeRange other) { }

	[CompilerGenerated]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_End() { }

	[CompilerGenerated]
	public int get_Start() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(HttpStatusCodeRange left, HttpStatusCodeRange right) { }

	public static HttpStatusCodeRange op_Implicit(HttpStatusCode statusCode) { }

	public static HttpStatusCodeRange op_Implicit(ValueTuple<Int32, Int32> range) { }

	public static HttpStatusCodeRange op_Implicit(int statusCode) { }

	public static HttpStatusCodeRange op_Implicit(ValueTuple<HttpStatusCode, HttpStatusCode> range) { }

	[CompilerGenerated]
	public static bool op_Inequality(HttpStatusCodeRange left, HttpStatusCodeRange right) { }

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_End(int value) { }

	[CompilerGenerated]
	public void set_Start(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

