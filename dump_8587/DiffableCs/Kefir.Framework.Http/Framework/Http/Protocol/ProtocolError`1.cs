namespace Framework.Http.Protocol;

[Nullable(0)]
[NullableContext(1)]
public abstract class ProtocolError : IEquatable<ProtocolError`1<T>>
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal sealed class InvalidFormat : ProtocolError<T>, IEquatable<InvalidFormat<T>>
	{
		[CompilerGenerated]
		private readonly int <StatusCode>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string <Content>k__BackingField; //Field offset: 0x0

		public string Content
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 57
		}

		public int StatusCode
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public InvalidFormat(int StatusCode, string Content) { }

		[CompilerGenerated]
		private InvalidFormat(InvalidFormat<T> original) { }

		[CompilerGenerated]
		public virtual ProtocolError<T> <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int StatusCode, out string Content) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public virtual bool Equals(ProtocolError<T> other) { }

		[CompilerGenerated]
		public override bool Equals(InvalidFormat<T> other) { }

		[CompilerGenerated]
		public string get_Content() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_StatusCode() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(InvalidFormat<T> left, InvalidFormat<T> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(InvalidFormat<T> left, InvalidFormat<T> right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Content(string value) { }

		[CompilerGenerated]
		public void set_StatusCode(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal sealed class NoResponse : ProtocolError<T>, IEquatable<NoResponse<T>>
	{
		[CompilerGenerated]
		private readonly string <Message>k__BackingField; //Field offset: 0x0

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 57
		}

		public string Message
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public NoResponse(string Message) { }

		[CompilerGenerated]
		private NoResponse(NoResponse<T> original) { }

		[CompilerGenerated]
		public virtual ProtocolError<T> <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Message) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public virtual bool Equals(ProtocolError<T> other) { }

		[CompilerGenerated]
		public override bool Equals(NoResponse<T> other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Message() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(NoResponse<T> left, NoResponse<T> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(NoResponse<T> left, NoResponse<T> right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Message(string value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal sealed class Rejected : ProtocolError<T>, IEquatable<Rejected<T>>
	{
		[CompilerGenerated]
		private readonly T <Error>k__BackingField; //Field offset: 0x0

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 57
		}

		public T Error
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Rejected(T Error) { }

		[CompilerGenerated]
		private Rejected(Rejected<T> original) { }

		[CompilerGenerated]
		public virtual ProtocolError<T> <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out T Error) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public virtual bool Equals(ProtocolError<T> other) { }

		[CompilerGenerated]
		public override bool Equals(Rejected<T> other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public T get_Error() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(Rejected<T> left, Rejected<T> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(Rejected<T> left, Rejected<T> right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Error(T value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal sealed class UnexpectedStatus : ProtocolError<T>, IEquatable<UnexpectedStatus<T>>
	{
		[CompilerGenerated]
		private readonly int <StatusCode>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly string <Content>k__BackingField; //Field offset: 0x0

		public string Content
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 57
		}

		public int StatusCode
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public UnexpectedStatus(int StatusCode, string Content) { }

		[CompilerGenerated]
		private UnexpectedStatus(UnexpectedStatus<T> original) { }

		[CompilerGenerated]
		public virtual ProtocolError<T> <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int StatusCode, out string Content) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public virtual bool Equals(ProtocolError<T> other) { }

		[CompilerGenerated]
		public override bool Equals(UnexpectedStatus<T> other) { }

		[CompilerGenerated]
		public string get_Content() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_StatusCode() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(UnexpectedStatus<T> left, UnexpectedStatus<T> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(UnexpectedStatus<T> left, UnexpectedStatus<T> right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Content(string value) { }

		[CompilerGenerated]
		public void set_StatusCode(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 56
	}

	[CompilerGenerated]
	protected ProtocolError`1(ProtocolError<T> original) { }

	protected ProtocolError`1() { }

	[CompilerGenerated]
	public abstract ProtocolError<T> <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override bool Equals(ProtocolError<T> other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(ProtocolError<T> left, ProtocolError<T> right) { }

	[CompilerGenerated]
	public static bool op_Inequality(ProtocolError<T> left, ProtocolError<T> right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

