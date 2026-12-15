namespace Framework.Network.Client.Host;

[Nullable(0)]
[NullableContext(1)]
public abstract class HostPacket : IEquatable<HostPacket>
{
	[Nullable(0)]
	internal class ErrorHostPacket : HostPacket, IEquatable<ErrorHostPacket>
	{
		[CompilerGenerated]
		private readonly int <ErrorCode>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int ErrorCode
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public ErrorHostPacket(int ErrorCode) { }

		[CompilerGenerated]
		protected ErrorHostPacket(ErrorHostPacket original) { }

		[CompilerGenerated]
		public virtual HostPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int ErrorCode) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(HostPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ErrorHostPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_ErrorCode() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ErrorHostPacket left, ErrorHostPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ErrorHostPacket left, ErrorHostPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ErrorCode(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ExceptionHostPacket : HostPacket, IEquatable<ExceptionHostPacket>
	{
		[CompilerGenerated]
		private readonly Exception <Exception>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public Exception Exception
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ExceptionHostPacket(Exception Exception) { }

		[CompilerGenerated]
		protected ExceptionHostPacket(ExceptionHostPacket original) { }

		[CompilerGenerated]
		public virtual HostPacket <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out Exception Exception) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(HostPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ExceptionHostPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public Exception get_Exception() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ExceptionHostPacket left, ExceptionHostPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ExceptionHostPacket left, ExceptionHostPacket right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Exception(Exception value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class StoppedHostPacket : HostPacket, IEquatable<StoppedHostPacket>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected StoppedHostPacket(StoppedHostPacket original) { }

		public StoppedHostPacket() { }

		[CompilerGenerated]
		public virtual HostPacket <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(HostPacket other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(StoppedHostPacket other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(StoppedHostPacket left, StoppedHostPacket right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(StoppedHostPacket left, StoppedHostPacket right) { }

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
	protected HostPacket(HostPacket original) { }

	protected HostPacket() { }

	[CompilerGenerated]
	public abstract HostPacket <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(HostPacket other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(HostPacket left, HostPacket right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(HostPacket left, HostPacket right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

