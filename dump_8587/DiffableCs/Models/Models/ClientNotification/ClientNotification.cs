namespace Models.ClientNotification;

[Nullable(0)]
[NullableContext(1)]
public abstract class ClientNotification : IEquatable<ClientNotification>
{
	[NullableContext(0)]
	internal class AchievementUnlocked : ClientNotification, IEquatable<AchievementUnlocked>
	{
		[CompilerGenerated]
		private readonly AchievementDescription <Achievement>k__BackingField; //Field offset: 0x10

		public AchievementDescription Achievement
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

		public AchievementUnlocked(AchievementDescription Achievement) { }

		[CompilerGenerated]
		protected AchievementUnlocked(AchievementUnlocked original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out AchievementDescription Achievement) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AchievementUnlocked other) { }

		[CompilerGenerated]
		public AchievementDescription get_Achievement() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AchievementUnlocked left, AchievementUnlocked right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AchievementUnlocked left, AchievementUnlocked right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Achievement(AchievementDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ChangePlotAddressFullSettlementError : ClientNotification, IEquatable<ChangePlotAddressFullSettlementError>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public ChangePlotAddressFullSettlementError() { }

		[CompilerGenerated]
		protected ChangePlotAddressFullSettlementError(ChangePlotAddressFullSettlementError original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ChangePlotAddressFullSettlementError other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ChangePlotAddressFullSettlementError left, ChangePlotAddressFullSettlementError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ChangePlotAddressFullSettlementError left, ChangePlotAddressFullSettlementError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ChangePlotAddressSlotOccupiedError : ClientNotification, IEquatable<ChangePlotAddressSlotOccupiedError>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public ChangePlotAddressSlotOccupiedError() { }

		[CompilerGenerated]
		protected ChangePlotAddressSlotOccupiedError(ChangePlotAddressSlotOccupiedError original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ChangePlotAddressSlotOccupiedError other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ChangePlotAddressSlotOccupiedError left, ChangePlotAddressSlotOccupiedError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ChangePlotAddressSlotOccupiedError left, ChangePlotAddressSlotOccupiedError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class ChargeCumulativeItems : ClientNotification, IEquatable<ChargeCumulativeItems>
	{
		[CompilerGenerated]
		private readonly InventoryItemDescription <Item>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <EarnedPoints>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly bool <IsCharged>k__BackingField; //Field offset: 0x1C

		public int EarnedPoints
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

		public bool IsCharged
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public InventoryItemDescription Item
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public ChargeCumulativeItems(InventoryItemDescription Item, int EarnedPoints, bool IsCharged) { }

		[CompilerGenerated]
		protected ChargeCumulativeItems(ChargeCumulativeItems original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out InventoryItemDescription Item, out int EarnedPoints, out bool IsCharged) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ChargeCumulativeItems other) { }

		[CompilerGenerated]
		public int get_EarnedPoints() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_IsCharged() { }

		[CompilerGenerated]
		public InventoryItemDescription get_Item() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ChargeCumulativeItems left, ChargeCumulativeItems right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ChargeCumulativeItems left, ChargeCumulativeItems right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_EarnedPoints(int value) { }

		[CompilerGenerated]
		public void set_IsCharged(bool value) { }

		[CompilerGenerated]
		public void set_Item(InventoryItemDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ConsumableItemEmptyResult : ClientNotification, IEquatable<ConsumableItemEmptyResult>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public ConsumableItemEmptyResult() { }

		[CompilerGenerated]
		protected ConsumableItemEmptyResult(ConsumableItemEmptyResult original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ConsumableItemEmptyResult other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ConsumableItemEmptyResult left, ConsumableItemEmptyResult right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ConsumableItemEmptyResult left, ConsumableItemEmptyResult right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class CopSalaryLimitReached : ClientNotification, IEquatable<CopSalaryLimitReached>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public CopSalaryLimitReached() { }

		[CompilerGenerated]
		protected CopSalaryLimitReached(CopSalaryLimitReached original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CopSalaryLimitReached other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CopSalaryLimitReached left, CopSalaryLimitReached right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CopSalaryLimitReached left, CopSalaryLimitReached right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class CriminalFled : ClientNotification, IEquatable<CriminalFled>
	{
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <ClanTag>k__BackingField; //Field offset: 0x20

		public string ClanTag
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

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public CriminalFled(long PublicId, string Name, string ClanTag) { }

		[CompilerGenerated]
		protected CriminalFled(CriminalFled original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string Name, out string ClanTag) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CriminalFled other) { }

		[CompilerGenerated]
		public string get_ClanTag() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CriminalFled left, CriminalFled right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CriminalFled left, CriminalFled right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanTag(string value) { }

		[CompilerGenerated]
		public void set_Name(string value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class CriminalNeutralized : ClientNotification, IEquatable<CriminalNeutralized>
	{
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <ClanTag>k__BackingField; //Field offset: 0x20

		public string ClanTag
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

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public CriminalNeutralized(long PublicId, string Name, string ClanTag) { }

		[CompilerGenerated]
		protected CriminalNeutralized(CriminalNeutralized original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string Name, out string ClanTag) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CriminalNeutralized other) { }

		[CompilerGenerated]
		public string get_ClanTag() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CriminalNeutralized left, CriminalNeutralized right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CriminalNeutralized left, CriminalNeutralized right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanTag(string value) { }

		[CompilerGenerated]
		public void set_Name(string value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class CriminalNeutralizeReward : ClientNotification, IEquatable<CriminalNeutralizeReward>
	{
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <ClanTag>k__BackingField; //Field offset: 0x20

		public string ClanTag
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

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public CriminalNeutralizeReward(long PublicId, string Name, string ClanTag) { }

		[CompilerGenerated]
		protected CriminalNeutralizeReward(CriminalNeutralizeReward original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string Name, out string ClanTag) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CriminalNeutralizeReward other) { }

		[CompilerGenerated]
		public string get_ClanTag() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CriminalNeutralizeReward left, CriminalNeutralizeReward right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CriminalNeutralizeReward left, CriminalNeutralizeReward right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanTag(string value) { }

		[CompilerGenerated]
		public void set_Name(string value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class DetentionPointsIncreased : ClientNotification, IEquatable<DetentionPointsIncreased>
	{
		[CompilerGenerated]
		private readonly DetentionPointsActionTypeDescription <ActionType>k__BackingField; //Field offset: 0x10

		public DetentionPointsActionTypeDescription ActionType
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

		public DetentionPointsIncreased(DetentionPointsActionTypeDescription ActionType) { }

		[CompilerGenerated]
		protected DetentionPointsIncreased(DetentionPointsIncreased original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out DetentionPointsActionTypeDescription ActionType) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(DetentionPointsIncreased other) { }

		[CompilerGenerated]
		public DetentionPointsActionTypeDescription get_ActionType() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(DetentionPointsIncreased left, DetentionPointsIncreased right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(DetentionPointsIncreased left, DetentionPointsIncreased right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ActionType(DetentionPointsActionTypeDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class EvictionFailed : ClientNotification, IEquatable<EvictionFailed>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public EvictionFailed() { }

		[CompilerGenerated]
		protected EvictionFailed(EvictionFailed original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(EvictionFailed other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(EvictionFailed left, EvictionFailed right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(EvictionFailed left, EvictionFailed right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class FindBattleError : ClientNotification, IEquatable<FindBattleError>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public FindBattleError() { }

		[CompilerGenerated]
		protected FindBattleError(FindBattleError original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(FindBattleError other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(FindBattleError left, FindBattleError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(FindBattleError left, FindBattleError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class FindClanBattleLimit : ClientNotification, IEquatable<FindClanBattleLimit>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public FindClanBattleLimit() { }

		[CompilerGenerated]
		protected FindClanBattleLimit(FindClanBattleLimit original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(FindClanBattleLimit other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(FindClanBattleLimit left, FindClanBattleLimit right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(FindClanBattleLimit left, FindClanBattleLimit right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class GrandHeist : ClientNotification, IEquatable<GrandHeist>
	{
		[CompilerGenerated]
		private readonly GrandHeistDescription <GrandHeistDescription>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public GrandHeistDescription GrandHeistDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public GrandHeist(GrandHeistDescription GrandHeistDescription) { }

		[CompilerGenerated]
		protected GrandHeist(GrandHeist original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out GrandHeistDescription GrandHeistDescription) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(GrandHeist other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public GrandHeistDescription get_GrandHeistDescription() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(GrandHeist left, GrandHeist right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(GrandHeist left, GrandHeist right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_GrandHeistDescription(GrandHeistDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class HideObjectChecked : ClientNotification, IEquatable<HideObjectChecked>
	{
		[CompilerGenerated]
		private readonly bool <IsEmpty>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public bool IsEmpty
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public HideObjectChecked(bool IsEmpty) { }

		[CompilerGenerated]
		protected HideObjectChecked(HideObjectChecked original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out bool IsEmpty) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(HideObjectChecked other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_IsEmpty() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(HideObjectChecked left, HideObjectChecked right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(HideObjectChecked left, HideObjectChecked right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_IsEmpty(bool value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class InventoryItemUsed : ClientNotification, IEquatable<InventoryItemUsed>
	{
		[CompilerGenerated]
		private readonly InventoryItemDescription <Item>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <Amount>k__BackingField; //Field offset: 0x18

		public int Amount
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

		public InventoryItemDescription Item
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public InventoryItemUsed(InventoryItemDescription Item, int Amount) { }

		[CompilerGenerated]
		protected InventoryItemUsed(InventoryItemUsed original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out InventoryItemDescription Item, out int Amount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(InventoryItemUsed other) { }

		[CompilerGenerated]
		public int get_Amount() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public InventoryItemDescription get_Item() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(InventoryItemUsed left, InventoryItemUsed right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(InventoryItemUsed left, InventoryItemUsed right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Amount(int value) { }

		[CompilerGenerated]
		public void set_Item(InventoryItemDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class InventorySpaceIsOver : ClientNotification, IEquatable<InventorySpaceIsOver>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public InventorySpaceIsOver() { }

		[CompilerGenerated]
		protected InventorySpaceIsOver(InventorySpaceIsOver original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(InventorySpaceIsOver other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(InventorySpaceIsOver left, InventorySpaceIsOver right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(InventorySpaceIsOver left, InventorySpaceIsOver right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class JoinSectorCenterLimit : ClientNotification, IEquatable<JoinSectorCenterLimit>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public JoinSectorCenterLimit() { }

		[CompilerGenerated]
		protected JoinSectorCenterLimit(JoinSectorCenterLimit original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(JoinSectorCenterLimit other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(JoinSectorCenterLimit left, JoinSectorCenterLimit right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(JoinSectorCenterLimit left, JoinSectorCenterLimit right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class JoinSettlementLimit : ClientNotification, IEquatable<JoinSettlementLimit>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public JoinSettlementLimit() { }

		[CompilerGenerated]
		protected JoinSettlementLimit(JoinSettlementLimit original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(JoinSettlementLimit other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(JoinSettlementLimit left, JoinSettlementLimit right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(JoinSettlementLimit left, JoinSettlementLimit right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class KillLog : ClientNotification, IEquatable<KillLog>
	{
		[CompilerGenerated]
		private readonly long <TargetPublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly bool <TargetIsDangerous>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <TargetName>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly string <TargetClanTag>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly PlayerRoleDescription <TargetRole>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly long <ActorPublicId>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly bool <ActorIsDangerous>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		private readonly string <ActorName>k__BackingField; //Field offset: 0x48
		[CompilerGenerated]
		private readonly string <ActorClanTag>k__BackingField; //Field offset: 0x50
		[CompilerGenerated]
		private readonly PlayerRoleDescription <ActorRole>k__BackingField; //Field offset: 0x58
		[CompilerGenerated]
		private readonly KillLogReasonDescription <Reason>k__BackingField; //Field offset: 0x60
		[CompilerGenerated]
		private readonly WeaponDescription <Weapon>k__BackingField; //Field offset: 0x68
		[CompilerGenerated]
		private readonly GrenadeDescription <Grenade>k__BackingField; //Field offset: 0x70

		public string ActorClanTag
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public bool ActorIsDangerous
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string ActorName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long ActorPublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public PlayerRoleDescription ActorRole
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

		public GrenadeDescription Grenade
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public KillLogReasonDescription Reason
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string TargetClanTag
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public bool TargetIsDangerous
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string TargetName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long TargetPublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public PlayerRoleDescription TargetRole
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public WeaponDescription Weapon
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public KillLog(long TargetPublicId, bool TargetIsDangerous, string TargetName, string TargetClanTag, PlayerRoleDescription TargetRole, long ActorPublicId, bool ActorIsDangerous, string ActorName, string ActorClanTag, PlayerRoleDescription ActorRole, KillLogReasonDescription Reason, WeaponDescription Weapon, GrenadeDescription Grenade) { }

		[CompilerGenerated]
		protected KillLog(KillLog original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long TargetPublicId, out bool TargetIsDangerous, out string TargetName, out string TargetClanTag, out PlayerRoleDescription TargetRole, out long ActorPublicId, out bool ActorIsDangerous, out string ActorName, out string ActorClanTag, out PlayerRoleDescription ActorRole, out KillLogReasonDescription Reason, out WeaponDescription Weapon, out GrenadeDescription Grenade) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KillLog other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public string get_ActorClanTag() { }

		[CompilerGenerated]
		public bool get_ActorIsDangerous() { }

		[CompilerGenerated]
		public string get_ActorName() { }

		[CompilerGenerated]
		public long get_ActorPublicId() { }

		[CompilerGenerated]
		public PlayerRoleDescription get_ActorRole() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public GrenadeDescription get_Grenade() { }

		[CompilerGenerated]
		public KillLogReasonDescription get_Reason() { }

		[CompilerGenerated]
		public string get_TargetClanTag() { }

		[CompilerGenerated]
		public bool get_TargetIsDangerous() { }

		[CompilerGenerated]
		public string get_TargetName() { }

		[CompilerGenerated]
		public long get_TargetPublicId() { }

		[CompilerGenerated]
		public PlayerRoleDescription get_TargetRole() { }

		[CompilerGenerated]
		public WeaponDescription get_Weapon() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(KillLog left, KillLog right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(KillLog left, KillLog right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ActorClanTag(string value) { }

		[CompilerGenerated]
		public void set_ActorIsDangerous(bool value) { }

		[CompilerGenerated]
		public void set_ActorName(string value) { }

		[CompilerGenerated]
		public void set_ActorPublicId(long value) { }

		[CompilerGenerated]
		public void set_ActorRole(PlayerRoleDescription value) { }

		[CompilerGenerated]
		public void set_Grenade(GrenadeDescription value) { }

		[CompilerGenerated]
		public void set_Reason(KillLogReasonDescription value) { }

		[CompilerGenerated]
		public void set_TargetClanTag(string value) { }

		[CompilerGenerated]
		public void set_TargetIsDangerous(bool value) { }

		[CompilerGenerated]
		public void set_TargetName(string value) { }

		[CompilerGenerated]
		public void set_TargetPublicId(long value) { }

		[CompilerGenerated]
		public void set_TargetRole(PlayerRoleDescription value) { }

		[CompilerGenerated]
		public void set_Weapon(WeaponDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class LocationPlotAlarm : ClientNotification, IEquatable<LocationPlotAlarm>
	{
		[CompilerGenerated]
		private readonly long <OwnerPublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <OwnerName>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string OwnerName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long OwnerPublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public LocationPlotAlarm(long OwnerPublicId, string OwnerName) { }

		[CompilerGenerated]
		protected LocationPlotAlarm(LocationPlotAlarm original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long OwnerPublicId, out string OwnerName) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(LocationPlotAlarm other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_OwnerName() { }

		[CompilerGenerated]
		public long get_OwnerPublicId() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(LocationPlotAlarm left, LocationPlotAlarm right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(LocationPlotAlarm left, LocationPlotAlarm right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_OwnerName(string value) { }

		[CompilerGenerated]
		public void set_OwnerPublicId(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class LootInfo : ClientNotification, IEquatable<LootInfo>
	{
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Amount", "IsLost"})]
		private readonly IReadOnlyCollection<ValueTuple`3<InventoryItemDescription, Int32, Boolean>> <Items>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Amount", "IsLost"})]
		public IReadOnlyCollection<ValueTuple`3<InventoryItemDescription, Int32, Boolean>> Items
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LootInfo(IReadOnlyCollection<ValueTuple`3<InventoryItemDescription, Int32, Boolean>> Items) { }

		[CompilerGenerated]
		protected LootInfo(LootInfo original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyCollection<ValueTuple`3<InventoryItemDescription, Int32, Boolean>>& Items) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(LootInfo other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IReadOnlyCollection<ValueTuple`3<InventoryItemDescription, Int32, Boolean>> get_Items() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(LootInfo left, LootInfo right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(LootInfo left, LootInfo right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Items(IReadOnlyCollection<ValueTuple`3<InventoryItemDescription, Int32, Boolean>> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class NewRealmCreated : ClientNotification, IEquatable<NewRealmCreated>
	{
		[CompilerGenerated]
		private readonly int <RealmId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly RealmTypeDescription <RealmType>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly int <FirstWordIndex>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly int <SecondWordIndex>k__BackingField; //Field offset: 0x24
		[CompilerGenerated]
		private readonly long <StartTs>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly RealmVersion <RealmVersion>k__BackingField; //Field offset: 0x30

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public int FirstWordIndex
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int RealmId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public RealmTypeDescription RealmType
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public RealmVersion RealmVersion
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int SecondWordIndex
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public long StartTs
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public NewRealmCreated(int RealmId, RealmTypeDescription RealmType, int FirstWordIndex, int SecondWordIndex, long StartTs, RealmVersion RealmVersion) { }

		[CompilerGenerated]
		protected NewRealmCreated(NewRealmCreated original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int RealmId, out RealmTypeDescription RealmType, out int FirstWordIndex, out int SecondWordIndex, out long StartTs, out RealmVersion RealmVersion) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(NewRealmCreated other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_FirstWordIndex() { }

		[CompilerGenerated]
		public int get_RealmId() { }

		[CompilerGenerated]
		public RealmTypeDescription get_RealmType() { }

		[CompilerGenerated]
		public RealmVersion get_RealmVersion() { }

		[CompilerGenerated]
		public int get_SecondWordIndex() { }

		[CompilerGenerated]
		public long get_StartTs() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(NewRealmCreated left, NewRealmCreated right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(NewRealmCreated left, NewRealmCreated right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_FirstWordIndex(int value) { }

		[CompilerGenerated]
		public void set_RealmId(int value) { }

		[CompilerGenerated]
		public void set_RealmType(RealmTypeDescription value) { }

		[CompilerGenerated]
		public void set_RealmVersion(RealmVersion value) { }

		[CompilerGenerated]
		public void set_SecondWordIndex(int value) { }

		[CompilerGenerated]
		public void set_StartTs(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class NotEmptyHideObjectUsed : ClientNotification, IEquatable<NotEmptyHideObjectUsed>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public NotEmptyHideObjectUsed() { }

		[CompilerGenerated]
		protected NotEmptyHideObjectUsed(NotEmptyHideObjectUsed original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(NotEmptyHideObjectUsed other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(NotEmptyHideObjectUsed left, NotEmptyHideObjectUsed right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(NotEmptyHideObjectUsed left, NotEmptyHideObjectUsed right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class PartyEnterError : ClientNotification, IEquatable<PartyEnterError>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public PartyEnterError() { }

		[CompilerGenerated]
		protected PartyEnterError(PartyEnterError original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PartyEnterError other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PartyEnterError left, PartyEnterError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PartyEnterError left, PartyEnterError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class PartyKicked : ClientNotification, IEquatable<PartyKicked>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public PartyKicked() { }

		[CompilerGenerated]
		protected PartyKicked(PartyKicked original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PartyKicked other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PartyKicked left, PartyKicked right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PartyKicked left, PartyKicked right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class PartySectorCenterLimit : ClientNotification, IEquatable<PartySectorCenterLimit>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public PartySectorCenterLimit() { }

		[CompilerGenerated]
		protected PartySectorCenterLimit(PartySectorCenterLimit original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PartySectorCenterLimit other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PartySectorCenterLimit left, PartySectorCenterLimit right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PartySectorCenterLimit left, PartySectorCenterLimit right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class PartySettlementLimit : ClientNotification, IEquatable<PartySettlementLimit>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public PartySettlementLimit() { }

		[CompilerGenerated]
		protected PartySettlementLimit(PartySettlementLimit original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PartySettlementLimit other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PartySettlementLimit left, PartySettlementLimit right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PartySettlementLimit left, PartySettlementLimit right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class PlotAlarm : ClientNotification, IEquatable<PlotAlarm>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public PlotAlarm() { }

		[CompilerGenerated]
		protected PlotAlarm(PlotAlarm original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PlotAlarm other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PlotAlarm left, PlotAlarm right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PlotAlarm left, PlotAlarm right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class PointOfInterestEmpty : ClientNotification, IEquatable<PointOfInterestEmpty>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public PointOfInterestEmpty() { }

		[CompilerGenerated]
		protected PointOfInterestEmpty(PointOfInterestEmpty original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(PointOfInterestEmpty other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(PointOfInterestEmpty left, PointOfInterestEmpty right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(PointOfInterestEmpty left, PointOfInterestEmpty right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class RobberArrested : ClientNotification, IEquatable<RobberArrested>
	{
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <RobberName>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <RobberClanTag>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly bool <IsWanted>k__BackingField; //Field offset: 0x28

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public bool IsWanted
		{
			[CompilerGenerated]
			 get { } //Length: 5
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

		public string RobberClanTag
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string RobberName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public RobberArrested(long PublicId, string RobberName, string RobberClanTag, bool IsWanted) { }

		[CompilerGenerated]
		protected RobberArrested(RobberArrested original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string RobberName, out string RobberClanTag, out bool IsWanted) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RobberArrested other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_IsWanted() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public string get_RobberClanTag() { }

		[CompilerGenerated]
		public string get_RobberName() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RobberArrested left, RobberArrested right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RobberArrested left, RobberArrested right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_IsWanted(bool value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		public void set_RobberClanTag(string value) { }

		[CompilerGenerated]
		public void set_RobberName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class RouletteBigWin : ClientNotification, IEquatable<RouletteBigWin>
	{
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <ClanTag>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly int <Amount>k__BackingField; //Field offset: 0x28

		public int Amount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string ClanTag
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

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public RouletteBigWin(long PublicId, string Name, string ClanTag, int Amount) { }

		[CompilerGenerated]
		protected RouletteBigWin(RouletteBigWin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string Name, out string ClanTag, out int Amount) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RouletteBigWin other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public int get_Amount() { }

		[CompilerGenerated]
		public string get_ClanTag() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RouletteBigWin left, RouletteBigWin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RouletteBigWin left, RouletteBigWin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Amount(int value) { }

		[CompilerGenerated]
		public void set_ClanTag(string value) { }

		[CompilerGenerated]
		public void set_Name(string value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class RouletteRoundResult : ClientNotification, IEquatable<RouletteRoundResult>
	{
		[CompilerGenerated]
		private readonly int <RouletteEntityId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"CharacterEntityId", "Reward"})]
		private readonly IReadOnlyCollection<ValueTuple`2<Int32, Int32>> <Winners>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public int RouletteEntityId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"CharacterEntityId", "Reward"})]
		public IReadOnlyCollection<ValueTuple`2<Int32, Int32>> Winners
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public RouletteRoundResult(int RouletteEntityId, IReadOnlyCollection<ValueTuple`2<Int32, Int32>> Winners) { }

		[CompilerGenerated]
		protected RouletteRoundResult(RouletteRoundResult original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int RouletteEntityId, out IReadOnlyCollection<ValueTuple`2<Int32, Int32>>& Winners) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RouletteRoundResult other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_RouletteEntityId() { }

		[CompilerGenerated]
		public IReadOnlyCollection<ValueTuple`2<Int32, Int32>> get_Winners() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RouletteRoundResult left, RouletteRoundResult right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RouletteRoundResult left, RouletteRoundResult right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_RouletteEntityId(int value) { }

		[CompilerGenerated]
		public void set_Winners(IReadOnlyCollection<ValueTuple`2<Int32, Int32>> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class RouletteWinningNumber : ClientNotification, IEquatable<RouletteWinningNumber>
	{
		[CompilerGenerated]
		private readonly int <RouletteEntityId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <WinningNumber>k__BackingField; //Field offset: 0x14

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int RouletteEntityId
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int WinningNumber
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public RouletteWinningNumber(int RouletteEntityId, int WinningNumber) { }

		[CompilerGenerated]
		protected RouletteWinningNumber(RouletteWinningNumber original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int RouletteEntityId, out int WinningNumber) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(RouletteWinningNumber other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_RouletteEntityId() { }

		[CompilerGenerated]
		public int get_WinningNumber() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(RouletteWinningNumber left, RouletteWinningNumber right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(RouletteWinningNumber left, RouletteWinningNumber right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_RouletteEntityId(int value) { }

		[CompilerGenerated]
		public void set_WinningNumber(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class StartHiding : ClientNotification, IEquatable<StartHiding>
	{
		[CompilerGenerated]
		private readonly LocationHideObjectDescription <HideObject>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public LocationHideObjectDescription HideObject
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public StartHiding(LocationHideObjectDescription HideObject) { }

		[CompilerGenerated]
		protected StartHiding(StartHiding original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocationHideObjectDescription HideObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(StartHiding other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public LocationHideObjectDescription get_HideObject() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(StartHiding left, StartHiding right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(StartHiding left, StartHiding right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_HideObject(LocationHideObjectDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class StopHiding : ClientNotification, IEquatable<StopHiding>
	{
		[CompilerGenerated]
		private readonly LocationHideObjectDescription <HideObject>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public LocationHideObjectDescription HideObject
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public StopHiding(LocationHideObjectDescription HideObject) { }

		[CompilerGenerated]
		protected StopHiding(StopHiding original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocationHideObjectDescription HideObject) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(StopHiding other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public LocationHideObjectDescription get_HideObject() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(StopHiding left, StopHiding right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(StopHiding left, StopHiding right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_HideObject(LocationHideObjectDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class TakeConquestItemsCashReward : ClientNotification, IEquatable<TakeConquestItemsCashReward>
	{
		[CompilerGenerated]
		private readonly string <ClanName>k__BackingField; //Field offset: 0x10

		public string ClanName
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

		public TakeConquestItemsCashReward(string ClanName) { }

		[CompilerGenerated]
		protected TakeConquestItemsCashReward(TakeConquestItemsCashReward original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string ClanName) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(TakeConquestItemsCashReward other) { }

		[CompilerGenerated]
		public string get_ClanName() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(TakeConquestItemsCashReward left, TakeConquestItemsCashReward right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(TakeConquestItemsCashReward left, TakeConquestItemsCashReward right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ClanName(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class TakeSettlementTax : ClientNotification, IEquatable<TakeSettlementTax>
	{
		[CompilerGenerated]
		private readonly long <PublicId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <OwnerName>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <OwnerClanTag>k__BackingField; //Field offset: 0x20

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string OwnerClanTag
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string OwnerName
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long PublicId
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public TakeSettlementTax(long PublicId, string OwnerName, string OwnerClanTag) { }

		[CompilerGenerated]
		protected TakeSettlementTax(TakeSettlementTax original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long PublicId, out string OwnerName, out string OwnerClanTag) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(TakeSettlementTax other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_OwnerClanTag() { }

		[CompilerGenerated]
		public string get_OwnerName() { }

		[CompilerGenerated]
		public long get_PublicId() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(TakeSettlementTax left, TakeSettlementTax right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(TakeSettlementTax left, TakeSettlementTax right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_OwnerClanTag(string value) { }

		[CompilerGenerated]
		public void set_OwnerName(string value) { }

		[CompilerGenerated]
		public void set_PublicId(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class VigilantNpcCall : ClientNotification, IEquatable<VigilantNpcCall>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public VigilantNpcCall() { }

		[CompilerGenerated]
		protected VigilantNpcCall(VigilantNpcCall original) { }

		[CompilerGenerated]
		public virtual ClientNotification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(ClientNotification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(VigilantNpcCall other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(VigilantNpcCall left, VigilantNpcCall right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(VigilantNpcCall left, VigilantNpcCall right) { }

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
	protected ClientNotification(ClientNotification original) { }

	protected ClientNotification() { }

	[CompilerGenerated]
	public abstract ClientNotification <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ClientNotification other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ClientNotification left, ClientNotification right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ClientNotification left, ClientNotification right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

