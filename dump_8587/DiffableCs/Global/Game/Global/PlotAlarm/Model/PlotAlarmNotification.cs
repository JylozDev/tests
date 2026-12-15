namespace Game.Global.PlotAlarm.Model;

[Nullable(0)]
[NullableContext(1)]
public abstract class PlotAlarmNotification : IEquatable<PlotAlarmNotification>
{
	[Nullable(0)]
	internal class Self : PlotAlarmNotification, IEquatable<Self>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public Self(long Ts, long PublicId) { }

		[CompilerGenerated]
		protected Self(Self original) { }

		[CompilerGenerated]
		public virtual PlotAlarmNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out long PublicId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PlotAlarmNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Self other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Self left, Self right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Self left, Self right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class User : PlotAlarmNotification, IEquatable<User>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x28

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public User(long Ts, long PublicId, string UserName) { }

		[CompilerGenerated]
		protected User(User original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual PlotAlarmNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out long PublicId, out string UserName) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PlotAlarmNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(User other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(User left, User right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(User left, User right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class UserWithSettlement : PlotAlarmNotification, IEquatable<UserWithSettlement>
	{
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly SectorDescription <Sector>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly SettlementDescription <Settlement>k__BackingField; //Field offset: 0x40

		public ClanRankDescription ClanRank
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

		public SectorDescription Sector
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public SettlementDescription Settlement
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public UserWithSettlement(long Ts, long PublicId, ClanRankDescription ClanRank, string UserName, SectorDescription Sector, SettlementDescription Settlement) { }

		[CompilerGenerated]
		protected UserWithSettlement(UserWithSettlement original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual PlotAlarmNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out long PublicId, out ClanRankDescription ClanRank, out string UserName, out SectorDescription Sector, out SettlementDescription Settlement) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(UserWithSettlement other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(PlotAlarmNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public SectorDescription get_Sector() { }

		[CompilerGenerated]
		public SettlementDescription get_Settlement() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(UserWithSettlement left, UserWithSettlement right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(UserWithSettlement left, UserWithSettlement right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_Sector(SectorDescription value) { }

		[CompilerGenerated]
		public void set_Settlement(SettlementDescription value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[CompilerGenerated]
	private readonly long <Ts>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <PublicId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Priory>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public int Priory
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long Ts
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	protected PlotAlarmNotification(long Ts, long PublicId, int Priory) { }

	[CompilerGenerated]
	protected PlotAlarmNotification(PlotAlarmNotification original) { }

	[CompilerGenerated]
	public abstract PlotAlarmNotification <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out long Ts, out long PublicId, out int Priory) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(PlotAlarmNotification other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_Priory() { }

	[CompilerGenerated]
	public long get_PublicId() { }

	[CompilerGenerated]
	public long get_Ts() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(PlotAlarmNotification left, PlotAlarmNotification right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(PlotAlarmNotification left, PlotAlarmNotification right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Priory(int value) { }

	[CompilerGenerated]
	public void set_PublicId(long value) { }

	[CompilerGenerated]
	public void set_Ts(long value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

