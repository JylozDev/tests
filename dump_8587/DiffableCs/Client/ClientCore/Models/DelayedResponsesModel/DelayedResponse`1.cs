namespace ClientCore.Models.DelayedResponsesModel;

[Nullable(0)]
[NullableContext(1)]
public abstract class DelayedResponse : IEquatable<DelayedResponse`1<T>>
{
	[Nullable(0)]
	internal class ClearError : DelayedResponse<T>, IEquatable<ClearError<T>>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 56
		}

		[CompilerGenerated]
		protected ClearError(ClearError<T> original) { }

		public ClearError() { }

		[CompilerGenerated]
		public virtual DelayedResponse<T> <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public virtual bool Equals(DelayedResponse<T> other) { }

		[CompilerGenerated]
		public override bool Equals(ClearError<T> other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(ClearError<T> left, ClearError<T> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(ClearError<T> left, ClearError<T> right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ParseError : DelayedResponse<T>, IEquatable<ParseError<T>>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 56
		}

		[CompilerGenerated]
		protected ParseError(ParseError<T> original) { }

		public ParseError() { }

		[CompilerGenerated]
		public virtual DelayedResponse<T> <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public virtual bool Equals(DelayedResponse<T> other) { }

		[CompilerGenerated]
		public override bool Equals(ParseError<T> other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(ParseError<T> left, ParseError<T> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(ParseError<T> left, ParseError<T> right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Result : DelayedResponse<T>, IEquatable<Result<T>>
	{
		[CompilerGenerated]
		private readonly T <Value>k__BackingField; //Field offset: 0x0

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 57
		}

		public T Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Result(T Value) { }

		[CompilerGenerated]
		protected Result(Result<T> original) { }

		[CompilerGenerated]
		public virtual DelayedResponse<T> <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out T Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public virtual bool Equals(DelayedResponse<T> other) { }

		[CompilerGenerated]
		public override bool Equals(Result<T> other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public T get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(Result<T> left, Result<T> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(Result<T> left, Result<T> right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(T value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class TimeoutError : DelayedResponse<T>, IEquatable<TimeoutError<T>>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 56
		}

		[CompilerGenerated]
		protected TimeoutError(TimeoutError<T> original) { }

		public TimeoutError() { }

		[CompilerGenerated]
		public virtual DelayedResponse<T> <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public virtual bool Equals(DelayedResponse<T> other) { }

		[CompilerGenerated]
		public override bool Equals(TimeoutError<T> other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(TimeoutError<T> left, TimeoutError<T> right) { }

		[CompilerGenerated]
		public static bool op_Inequality(TimeoutError<T> left, TimeoutError<T> right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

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
	protected DelayedResponse`1(DelayedResponse<T> original) { }

	protected DelayedResponse`1() { }

	[CompilerGenerated]
	public abstract DelayedResponse<T> <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override bool Equals(DelayedResponse<T> other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(DelayedResponse<T> left, DelayedResponse<T> right) { }

	[CompilerGenerated]
	public static bool op_Inequality(DelayedResponse<T> left, DelayedResponse<T> right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

