namespace Game.Global.Reputation;

[Nullable(0)]
[NullableContext(1)]
public abstract class ReputationMode : IEquatable<ReputationMode>
{
	[Nullable(0)]
	internal class Close : ReputationMode, IEquatable<Close>
	{
		[CompilerGenerated]
		private readonly StepBlackScreenType <StepBlackScreen>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public StepBlackScreenType StepBlackScreen
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Close(StepBlackScreenType StepBlackScreen) { }

		[CompilerGenerated]
		protected Close(Close original) { }

		[CompilerGenerated]
		public virtual ReputationMode <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out StepBlackScreenType StepBlackScreen) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ReputationMode other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Close other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public StepBlackScreenType get_StepBlackScreen() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Close left, Close right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Close left, Close right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_StepBlackScreen(StepBlackScreenType value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class Main : ReputationMode, IEquatable<Main>
	{
		[CompilerGenerated]
		private readonly StepBlackScreenType <StepBlackScreen>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public StepBlackScreenType StepBlackScreen
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Main(StepBlackScreenType StepBlackScreen) { }

		[CompilerGenerated]
		protected Main(Main original) { }

		[CompilerGenerated]
		public virtual ReputationMode <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out StepBlackScreenType StepBlackScreen) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ReputationMode other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Main other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public StepBlackScreenType get_StepBlackScreen() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Main left, Main right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Main left, Main right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_StepBlackScreen(StepBlackScreenType value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal enum StepBlackScreenType : int
	{
		None = 0,
		StartBlackScreen = 1,
		PlayingBlackScreen = 2,
		EndBlackScreen = 3,
	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected ReputationMode(ReputationMode original) { }

	protected ReputationMode() { }

	[CompilerGenerated]
	public abstract ReputationMode <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ReputationMode other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ReputationMode left, ReputationMode right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ReputationMode left, ReputationMode right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

