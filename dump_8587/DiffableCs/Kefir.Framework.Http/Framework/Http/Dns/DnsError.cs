namespace Framework.Http.Dns;

[Nullable(0)]
[NullableContext(1)]
public abstract class DnsError : IEquatable<DnsError>
{
	[Nullable(0)]
	internal class Exception : DnsError, IEquatable<Exception>
	{
		[CompilerGenerated]
		private readonly Exception <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public Exception Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Exception(Exception Value) { }

		[CompilerGenerated]
		protected Exception(Exception original) { }

		[CompilerGenerated]
		public virtual DnsError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Exception Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(DnsError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Exception other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public Exception get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Exception left, Exception right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Exception left, Exception right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(Exception value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class Timeout : DnsError, IEquatable<Timeout>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected Timeout(Timeout original) { }

		public Timeout() { }

		[CompilerGenerated]
		public virtual DnsError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(DnsError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Timeout other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Timeout left, Timeout right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Timeout left, Timeout right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected DnsError(DnsError original) { }

	protected DnsError() { }

	[CompilerGenerated]
	public abstract DnsError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(DnsError other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(DnsError left, DnsError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(DnsError left, DnsError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

