namespace Game.Global.ServerShutdownNotifications;

[Nullable(0)]
[NullableContext(1)]
public abstract class ServerShutdownTime : IEquatable<ServerShutdownTime>
{
	[Nullable(0)]
	internal class Dynamic : ServerShutdownTime, IEquatable<Dynamic>
	{
		[CompilerGenerated]
		private readonly long <EndTs>k__BackingField; //Field offset: 0x10

		public long EndTs
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public Dynamic(long EndTs) { }

		[CompilerGenerated]
		protected Dynamic(Dynamic original) { }

		[CompilerGenerated]
		public virtual ServerShutdownTime <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long EndTs) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ServerShutdownTime other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Dynamic other) { }

		[CompilerGenerated]
		public long get_EndTs() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Dynamic left, Dynamic right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Dynamic left, Dynamic right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EndTs(long value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class Static : ServerShutdownTime, IEquatable<Static>
	{
		[CompilerGenerated]
		private readonly TimeSpan <Time>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly long <NotificationDuration>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public long NotificationDuration
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public TimeSpan Time
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public Static(TimeSpan Time, long NotificationDuration) { }

		[CompilerGenerated]
		protected Static(Static original) { }

		[CompilerGenerated]
		public virtual ServerShutdownTime <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out TimeSpan Time, out long NotificationDuration) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ServerShutdownTime other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Static other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_NotificationDuration() { }

		[CompilerGenerated]
		public TimeSpan get_Time() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Static left, Static right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Static left, Static right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_NotificationDuration(long value) { }

		[CompilerGenerated]
		public void set_Time(TimeSpan value) { }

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
	protected ServerShutdownTime(ServerShutdownTime original) { }

	protected ServerShutdownTime() { }

	[CompilerGenerated]
	public abstract ServerShutdownTime <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ServerShutdownTime other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ServerShutdownTime left, ServerShutdownTime right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ServerShutdownTime left, ServerShutdownTime right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

