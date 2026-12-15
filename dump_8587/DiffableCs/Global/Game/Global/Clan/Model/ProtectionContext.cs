namespace Game.Global.Clan.Model;

public abstract class ProtectionContext : IEquatable<ProtectionContext>
{
	internal class ConquestObject : ProtectionContext, IEquatable<ConquestObject>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <Description>k__BackingField; //Field offset: 0x20

		public ClanConquestObjectTypeDescription Description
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

		public ConquestObject(ClanConquestObjectTypeDescription Description) { }

		[CompilerGenerated]
		protected ConquestObject(ConquestObject original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ProtectionContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out ClanConquestObjectTypeDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ProtectionContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ConquestObject other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		public virtual int GetBetMinAmount(RealmVersion realmVersion) { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ConquestObject left, ConquestObject right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ConquestObject left, ConquestObject right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Sector : ProtectionContext, IEquatable<Sector>
	{
		[CompilerGenerated]
		private readonly SectorDescription <Description>k__BackingField; //Field offset: 0x20

		public SectorDescription Description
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

		public Sector(SectorDescription Description) { }

		[CompilerGenerated]
		protected Sector(Sector original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ProtectionContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ProtectionContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Sector other) { }

		[CompilerGenerated]
		public SectorDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		public virtual int GetBetMinAmount(RealmVersion realmVersion) { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Sector left, Sector right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Sector left, Sector right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[CompilerGenerated]
	private readonly ClanBattleAuctionPeriodConfig <ClanBattleAuctionPeriodConfig>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ClanBattleTierDescription <ClanBattleTier>k__BackingField; //Field offset: 0x18

	public ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanBattleTierDescription ClanBattleTier
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	protected ProtectionContext(ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig, ClanBattleTierDescription ClanBattleTier) { }

	[CompilerGenerated]
	protected ProtectionContext(ProtectionContext original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract ProtectionContext <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out ClanBattleAuctionPeriodConfig ClanBattleAuctionPeriodConfig, out ClanBattleTierDescription ClanBattleTier) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ProtectionContext other) { }

	[CompilerGenerated]
	public ClanBattleAuctionPeriodConfig get_ClanBattleAuctionPeriodConfig() { }

	[CompilerGenerated]
	public ClanBattleTierDescription get_ClanBattleTier() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	public abstract int GetBetMinAmount(RealmVersion realmVersion) { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ProtectionContext left, ProtectionContext right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ProtectionContext left, ProtectionContext right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ClanBattleAuctionPeriodConfig(ClanBattleAuctionPeriodConfig value) { }

	[CompilerGenerated]
	public void set_ClanBattleTier(ClanBattleTierDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

