namespace Models.References.Clan;

public abstract class ClanLogValue : IEquatable<ClanLogValue>
{
	internal class AddCoins : ClanLogValue, IEquatable<AddCoins>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly int <CoinsAmount>k__BackingField; //Field offset: 0x38

		public ClanRankDescription ClanRank
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int CoinsAmount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public AddCoins(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, int CoinsAmount) { }

		[CompilerGenerated]
		protected AddCoins(AddCoins original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out int CoinsAmount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AddCoins other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		public int get_CoinsAmount() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AddCoins left, AddCoins right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AddCoins left, AddCoins right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_CoinsAmount(int value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class AddObjectBet : ClanLogValue, IEquatable<AddObjectBet>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly int <CoinsAmount>k__BackingField; //Field offset: 0x40

		public ClanConquestObjectTypeDescription ClanConquestObject
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanRankDescription ClanRank
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int CoinsAmount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public AddObjectBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, ClanConquestObjectTypeDescription ClanConquestObject, int CoinsAmount) { }

		[CompilerGenerated]
		protected AddObjectBet(AddObjectBet original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out ClanConquestObjectTypeDescription ClanConquestObject, out int CoinsAmount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AddObjectBet other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		public int get_CoinsAmount() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AddObjectBet left, AddObjectBet right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AddObjectBet left, AddObjectBet right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_CoinsAmount(int value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class AddOwnedClanConquestObjectByAppointmentWin : ClanLogValue, IEquatable<AddOwnedClanConquestObjectByAppointmentWin>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x20

		public ClanConquestObjectTypeDescription ClanConquestObject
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

		public AddOwnedClanConquestObjectByAppointmentWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		protected AddOwnedClanConquestObjectByAppointmentWin(AddOwnedClanConquestObjectByAppointmentWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AddOwnedClanConquestObjectByAppointmentWin other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AddOwnedClanConquestObjectByAppointmentWin left, AddOwnedClanConquestObjectByAppointmentWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AddOwnedClanConquestObjectByAppointmentWin left, AddOwnedClanConquestObjectByAppointmentWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class AddOwnedClanConquestObjectByBetWin : ClanLogValue, IEquatable<AddOwnedClanConquestObjectByBetWin>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x20

		public ClanConquestObjectTypeDescription ClanConquestObject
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

		public AddOwnedClanConquestObjectByBetWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		protected AddOwnedClanConquestObjectByBetWin(AddOwnedClanConquestObjectByBetWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AddOwnedClanConquestObjectByBetWin other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AddOwnedClanConquestObjectByBetWin left, AddOwnedClanConquestObjectByBetWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AddOwnedClanConquestObjectByBetWin left, AddOwnedClanConquestObjectByBetWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class AddOwnedClanConquestSectorByAppointmentWin : ClanLogValue, IEquatable<AddOwnedClanConquestSectorByAppointmentWin>
	{
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x20

		public SectorDescription ClanConquestSector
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

		public AddOwnedClanConquestSectorByAppointmentWin(long Ts, SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		protected AddOwnedClanConquestSectorByAppointmentWin(AddOwnedClanConquestSectorByAppointmentWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AddOwnedClanConquestSectorByAppointmentWin other) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AddOwnedClanConquestSectorByAppointmentWin left, AddOwnedClanConquestSectorByAppointmentWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AddOwnedClanConquestSectorByAppointmentWin left, AddOwnedClanConquestSectorByAppointmentWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class AddOwnedClanConquestSectorByBetWin : ClanLogValue, IEquatable<AddOwnedClanConquestSectorByBetWin>
	{
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x20

		public SectorDescription ClanConquestSector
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

		public AddOwnedClanConquestSectorByBetWin(long Ts, SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		protected AddOwnedClanConquestSectorByBetWin(AddOwnedClanConquestSectorByBetWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AddOwnedClanConquestSectorByBetWin other) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AddOwnedClanConquestSectorByBetWin left, AddOwnedClanConquestSectorByBetWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AddOwnedClanConquestSectorByBetWin left, AddOwnedClanConquestSectorByBetWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class AddSectorBet : ClanLogValue, IEquatable<AddSectorBet>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly int <CoinsAmount>k__BackingField; //Field offset: 0x40

		public SectorDescription ClanConquestSector
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanRankDescription ClanRank
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int CoinsAmount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public AddSectorBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription ClanConquestSector, int CoinsAmount) { }

		[CompilerGenerated]
		protected AddSectorBet(AddSectorBet original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription ClanConquestSector, out int CoinsAmount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AddSectorBet other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		public int get_CoinsAmount() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AddSectorBet left, AddSectorBet right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AddSectorBet left, AddSectorBet right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_CoinsAmount(int value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class ClanChangeRank : ClanLogValue, IEquatable<ClanChangeRank>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30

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

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanChangeRank(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank) { }

		[CompilerGenerated]
		protected ClanChangeRank(ClanChangeRank original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ClanChangeRank other) { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ClanChangeRank left, ClanChangeRank right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ClanChangeRank left, ClanChangeRank right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class ClanJoin : ClanLogValue, IEquatable<ClanJoin>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30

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

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanJoin(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank) { }

		[CompilerGenerated]
		protected ClanJoin(ClanJoin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ClanJoin other) { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ClanJoin left, ClanJoin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ClanJoin left, ClanJoin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class ClanKick : ClanLogValue, IEquatable<ClanKick>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30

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

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanKick(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank) { }

		[CompilerGenerated]
		protected ClanKick(ClanKick original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ClanKick other) { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ClanKick left, ClanKick right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ClanKick left, ClanKick right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class ClanLeave : ClanLogValue, IEquatable<ClanLeave>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30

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

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanLeave(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank) { }

		[CompilerGenerated]
		protected ClanLeave(ClanLeave original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ClanLeave other) { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ClanLeave left, ClanLeave right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ClanLeave left, ClanLeave right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class MemberPlotAlarm : ClanLogValue, IEquatable<MemberPlotAlarm>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30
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

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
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

		public MemberPlotAlarm(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription Sector, SettlementDescription Settlement) { }

		[CompilerGenerated]
		protected MemberPlotAlarm(MemberPlotAlarm original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription Sector, out SettlementDescription Settlement) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(MemberPlotAlarm other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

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
		public static bool op_Equality(MemberPlotAlarm left, MemberPlotAlarm right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(MemberPlotAlarm left, MemberPlotAlarm right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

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

	internal class ObjectAppointmentLose : ClanLogValue, IEquatable<ObjectAppointmentLose>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x20

		public ClanConquestObjectTypeDescription ClanConquestObject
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

		public ObjectAppointmentLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		protected ObjectAppointmentLose(ObjectAppointmentLose original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ObjectAppointmentLose other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ObjectAppointmentLose left, ObjectAppointmentLose right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ObjectAppointmentLose left, ObjectAppointmentLose right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class ObjectAppointmentWin : ClanLogValue, IEquatable<ObjectAppointmentWin>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x20

		public ClanConquestObjectTypeDescription ClanConquestObject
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

		public ObjectAppointmentWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		protected ObjectAppointmentWin(ObjectAppointmentWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ObjectAppointmentWin other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ObjectAppointmentWin left, ObjectAppointmentWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ObjectAppointmentWin left, ObjectAppointmentWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class ObjectBetLose : ClanLogValue, IEquatable<ObjectBetLose>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x20

		public ClanConquestObjectTypeDescription ClanConquestObject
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

		public ObjectBetLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		protected ObjectBetLose(ObjectBetLose original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ObjectBetLose other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ObjectBetLose left, ObjectBetLose right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ObjectBetLose left, ObjectBetLose right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class ObjectBetWin : ClanLogValue, IEquatable<ObjectBetWin>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x20

		public ClanConquestObjectTypeDescription ClanConquestObject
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

		public ObjectBetWin(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		protected ObjectBetWin(ObjectBetWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ObjectBetWin other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ObjectBetWin left, ObjectBetWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ObjectBetWin left, ObjectBetWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class RemoveObjectBet : ClanLogValue, IEquatable<RemoveObjectBet>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly int <CoinsAmount>k__BackingField; //Field offset: 0x40

		public ClanConquestObjectTypeDescription ClanConquestObject
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanRankDescription ClanRank
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int CoinsAmount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public RemoveObjectBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, ClanConquestObjectTypeDescription ClanConquestObject, int CoinsAmount) { }

		[CompilerGenerated]
		protected RemoveObjectBet(RemoveObjectBet original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out ClanConquestObjectTypeDescription ClanConquestObject, out int CoinsAmount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RemoveObjectBet other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		public int get_CoinsAmount() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RemoveObjectBet left, RemoveObjectBet right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RemoveObjectBet left, RemoveObjectBet right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_CoinsAmount(int value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class RemoveOwnedClanConquestObjectByAppointmentLose : ClanLogValue, IEquatable<RemoveOwnedClanConquestObjectByAppointmentLose>
	{
		[CompilerGenerated]
		private readonly ClanConquestObjectTypeDescription <ClanConquestObject>k__BackingField; //Field offset: 0x20

		public ClanConquestObjectTypeDescription ClanConquestObject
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

		public RemoveOwnedClanConquestObjectByAppointmentLose(long Ts, ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		protected RemoveOwnedClanConquestObjectByAppointmentLose(RemoveOwnedClanConquestObjectByAppointmentLose original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out ClanConquestObjectTypeDescription ClanConquestObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RemoveOwnedClanConquestObjectByAppointmentLose other) { }

		[CompilerGenerated]
		public ClanConquestObjectTypeDescription get_ClanConquestObject() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RemoveOwnedClanConquestObjectByAppointmentLose left, RemoveOwnedClanConquestObjectByAppointmentLose right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RemoveOwnedClanConquestObjectByAppointmentLose left, RemoveOwnedClanConquestObjectByAppointmentLose right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestObject(ClanConquestObjectTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class RemoveOwnedClanConquestSectorByAppointmentLose : ClanLogValue, IEquatable<RemoveOwnedClanConquestSectorByAppointmentLose>
	{
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x20

		public SectorDescription ClanConquestSector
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

		public RemoveOwnedClanConquestSectorByAppointmentLose(long Ts, SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		protected RemoveOwnedClanConquestSectorByAppointmentLose(RemoveOwnedClanConquestSectorByAppointmentLose original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RemoveOwnedClanConquestSectorByAppointmentLose other) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RemoveOwnedClanConquestSectorByAppointmentLose left, RemoveOwnedClanConquestSectorByAppointmentLose right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RemoveOwnedClanConquestSectorByAppointmentLose left, RemoveOwnedClanConquestSectorByAppointmentLose right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class RemoveSectorBet : ClanLogValue, IEquatable<RemoveSectorBet>
	{
		[CompilerGenerated]
		private readonly string <UserName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly ClanRankDescription <ClanRank>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly int <CoinsAmount>k__BackingField; //Field offset: 0x40

		public SectorDescription ClanConquestSector
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ClanRankDescription ClanRank
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int CoinsAmount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public string UserName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public RemoveSectorBet(long Ts, string UserName, long PublicId, ClanRankDescription ClanRank, SectorDescription ClanConquestSector, int CoinsAmount) { }

		[CompilerGenerated]
		protected RemoveSectorBet(RemoveSectorBet original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out string UserName, out long PublicId, out ClanRankDescription ClanRank, out SectorDescription ClanConquestSector, out int CoinsAmount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RemoveSectorBet other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		public ClanRankDescription get_ClanRank() { }

		[CompilerGenerated]
		public int get_CoinsAmount() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_UserName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RemoveSectorBet left, RemoveSectorBet right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RemoveSectorBet left, RemoveSectorBet right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		public void set_ClanRank(ClanRankDescription value) { }

		[CompilerGenerated]
		public void set_CoinsAmount(int value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_UserName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class SectorAppointmentLose : ClanLogValue, IEquatable<SectorAppointmentLose>
	{
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x20

		public SectorDescription ClanConquestSector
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

		public SectorAppointmentLose(long Ts, SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		protected SectorAppointmentLose(SectorAppointmentLose original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SectorAppointmentLose other) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SectorAppointmentLose left, SectorAppointmentLose right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SectorAppointmentLose left, SectorAppointmentLose right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class SectorAppointmentWin : ClanLogValue, IEquatable<SectorAppointmentWin>
	{
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x20

		public SectorDescription ClanConquestSector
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

		public SectorAppointmentWin(long Ts, SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		protected SectorAppointmentWin(SectorAppointmentWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SectorAppointmentWin other) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SectorAppointmentWin left, SectorAppointmentWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SectorAppointmentWin left, SectorAppointmentWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class SectorBetLose : ClanLogValue, IEquatable<SectorBetLose>
	{
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x20

		public SectorDescription ClanConquestSector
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

		public SectorBetLose(long Ts, SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		protected SectorBetLose(SectorBetLose original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SectorBetLose other) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SectorBetLose left, SectorBetLose right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SectorBetLose left, SectorBetLose right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class SectorBetWin : ClanLogValue, IEquatable<SectorBetWin>
	{
		[CompilerGenerated]
		private readonly SectorDescription <ClanConquestSector>k__BackingField; //Field offset: 0x20

		public SectorDescription ClanConquestSector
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

		public SectorBetWin(long Ts, SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		protected SectorBetWin(SectorBetWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClanLogValue <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Ts, out SectorDescription ClanConquestSector) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClanLogValue other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SectorBetWin other) { }

		[CompilerGenerated]
		public SectorDescription get_ClanConquestSector() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SectorBetWin left, SectorBetWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SectorBetWin left, SectorBetWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanConquestSector(SectorDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[CompilerGenerated]
	private readonly ClanLogTypeDescription <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <Ts>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public long Ts
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ClanLogTypeDescription Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected ClanLogValue(ClanLogTypeDescription Type, long Ts) { }

	[CompilerGenerated]
	protected ClanLogValue(ClanLogValue original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract ClanLogValue <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out ClanLogTypeDescription Type, out long Ts) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ClanLogValue other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public long get_Ts() { }

	[CompilerGenerated]
	public ClanLogTypeDescription get_Type() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ClanLogValue left, ClanLogValue right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ClanLogValue left, ClanLogValue right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Ts(long value) { }

	[CompilerGenerated]
	public void set_Type(ClanLogTypeDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

