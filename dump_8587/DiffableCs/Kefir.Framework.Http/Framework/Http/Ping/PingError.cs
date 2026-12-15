namespace Framework.Http.Ping;

[Nullable(0)]
[NullableContext(1)]
public abstract class PingError : IEquatable<PingError>
{
	[Nullable(0)]
	internal class Exception : PingError, IEquatable<Exception>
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
		public virtual PingError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Exception Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PingError other) { }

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
	internal class Failed : PingError, IEquatable<Failed>
	{
		[CompilerGenerated]
		private readonly IPStatus <Status>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public IPStatus Status
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Failed(IPStatus Status) { }

		[CompilerGenerated]
		protected Failed(Failed original) { }

		[CompilerGenerated]
		public virtual PingError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IPStatus Status) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PingError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Failed other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IPStatus get_Status() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Failed left, Failed right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Failed left, Failed right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Status(IPStatus value) { }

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
	protected PingError(PingError original) { }

	protected PingError() { }

	[CompilerGenerated]
	public abstract PingError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(PingError other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(PingError left, PingError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(PingError left, PingError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

