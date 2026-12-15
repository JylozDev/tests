namespace Game.Global.TooltipMini;

public abstract class TooltipMiniContext : IEquatable<TooltipMiniContext>
{
	internal class BuyerBonus : TooltipMiniContext, IEquatable<BuyerBonus>
	{
		[CompilerGenerated]
		private readonly LocalizedString <DescriptionLabel>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly DescriptionState <State>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"levelNumber", "percentValue", "isSelect"})]
		private List<ValueTuple`3<String, String, Boolean>> <BuyerBonusesInfo>k__BackingField; //Field offset: 0x20

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"levelNumber", "percentValue", "isSelect"})]
		public private List<ValueTuple`3<String, String, Boolean>> BuyerBonusesInfo
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public LocalizedString DescriptionLabel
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

		public DescriptionState State
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public BuyerBonus(LocalizedString DescriptionLabel, DescriptionState State) { }

		[CompilerGenerated]
		protected BuyerBonus(BuyerBonus original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TooltipMiniContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString DescriptionLabel, out DescriptionState State) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TooltipMiniContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BuyerBonus other) { }

		[CompilerGenerated]
		public List<ValueTuple`3<String, String, Boolean>> get_BuyerBonusesInfo() { }

		[CompilerGenerated]
		public LocalizedString get_DescriptionLabel() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public DescriptionState get_State() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BuyerBonus left, BuyerBonus right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BuyerBonus left, BuyerBonus right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		private void set_BuyerBonusesInfo(List<ValueTuple`3<String, String, Boolean>> value) { }

		[CompilerGenerated]
		public void set_DescriptionLabel(LocalizedString value) { }

		[CompilerGenerated]
		public void set_State(DescriptionState value) { }

		public void SetBuyerBonusesInfo(List<ValueTuple`3<String, String, Boolean>> buyerBonusesInfo) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class CurrencyExchange : TooltipMiniContext, IEquatable<CurrencyExchange>
	{
		[CompilerGenerated]
		private readonly LocalizedString <BuyTitle>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		private readonly ValueTuple<String, String, Boolean>[] <BuyDescriptions>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly LocalizedString <SellTitle>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		private readonly ValueTuple<String, String, Boolean>[] <SellDescriptions>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly DescriptionState <State>k__BackingField; //Field offset: 0x30

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		public ValueTuple<String, String, Boolean>[] BuyDescriptions
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString BuyTitle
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

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		public ValueTuple<String, String, Boolean>[] SellDescriptions
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString SellTitle
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public DescriptionState State
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public CurrencyExchange(LocalizedString BuyTitle, ValueTuple<String, String, Boolean>[] BuyDescriptions, LocalizedString SellTitle, ValueTuple<String, String, Boolean>[] SellDescriptions, DescriptionState State = 1) { }

		[CompilerGenerated]
		protected CurrencyExchange(CurrencyExchange original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TooltipMiniContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString BuyTitle, out ValueTuple<String, String, Boolean>[]& BuyDescriptions, out LocalizedString SellTitle, out ValueTuple<String, String, Boolean>[]& SellDescriptions, out DescriptionState State) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CurrencyExchange other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TooltipMiniContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public ValueTuple<String, String, Boolean>[] get_BuyDescriptions() { }

		[CompilerGenerated]
		public LocalizedString get_BuyTitle() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public ValueTuple<String, String, Boolean>[] get_SellDescriptions() { }

		[CompilerGenerated]
		public LocalizedString get_SellTitle() { }

		[CompilerGenerated]
		public DescriptionState get_State() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CurrencyExchange left, CurrencyExchange right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CurrencyExchange left, CurrencyExchange right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_BuyDescriptions(ValueTuple<String, String, Boolean>[] value) { }

		[CompilerGenerated]
		public void set_BuyTitle(LocalizedString value) { }

		[CompilerGenerated]
		public void set_SellDescriptions(ValueTuple<String, String, Boolean>[] value) { }

		[CompilerGenerated]
		public void set_SellTitle(LocalizedString value) { }

		[CompilerGenerated]
		public void set_State(DescriptionState value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Description : TooltipMiniContext, IEquatable<Description>
	{
		[CompilerGenerated]
		private readonly LocalizedString <Title>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly LocalizedString <Value>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly DescriptionState <State>k__BackingField; //Field offset: 0x20

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public DescriptionState State
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public LocalizedString Title
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Description(LocalizedString Title, LocalizedString Value, DescriptionState State = 0) { }

		[CompilerGenerated]
		protected Description(Description original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TooltipMiniContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Title, out LocalizedString Value, out DescriptionState State) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TooltipMiniContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Description other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public DescriptionState get_State() { }

		[CompilerGenerated]
		public LocalizedString get_Title() { }

		[CompilerGenerated]
		public LocalizedString get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Description left, Description right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Description left, Description right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_State(DescriptionState value) { }

		[CompilerGenerated]
		public void set_Title(LocalizedString value) { }

		[CompilerGenerated]
		public void set_Value(LocalizedString value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class DescriptionProtection : TooltipMiniContext, IEquatable<DescriptionProtection>
	{
		[CompilerGenerated]
		private readonly LocalizedString <Title>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly LocalizedString <Info>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly LocalizedString <BasicProtection>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly LocalizedString <AdditionalProtection>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly LocalizedString <BuildingProtection>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private readonly DefenseBlockPrivateModel <Block>k__BackingField; //Field offset: 0x38
		[CompilerGenerated]
		private readonly int <BuildingProtectionValue>k__BackingField; //Field offset: 0x40
		[CompilerGenerated]
		private readonly DescriptionState <State>k__BackingField; //Field offset: 0x44

		public LocalizedString AdditionalProtection
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString BasicProtection
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public DefenseBlockPrivateModel Block
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString BuildingProtection
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int BuildingProtectionValue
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

		public LocalizedString Info
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public DescriptionState State
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public LocalizedString Title
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public DescriptionProtection(LocalizedString Title, LocalizedString Info, LocalizedString BasicProtection, LocalizedString AdditionalProtection, LocalizedString BuildingProtection, DefenseBlockPrivateModel Block, int BuildingProtectionValue, DescriptionState State = 0) { }

		[CompilerGenerated]
		protected DescriptionProtection(DescriptionProtection original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TooltipMiniContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Title, out LocalizedString Info, out LocalizedString BasicProtection, out LocalizedString AdditionalProtection, out LocalizedString BuildingProtection, out DefenseBlockPrivateModel Block, out int BuildingProtectionValue, out DescriptionState State) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(DescriptionProtection other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TooltipMiniContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public LocalizedString get_AdditionalProtection() { }

		[CompilerGenerated]
		public LocalizedString get_BasicProtection() { }

		[CompilerGenerated]
		public DefenseBlockPrivateModel get_Block() { }

		[CompilerGenerated]
		public LocalizedString get_BuildingProtection() { }

		[CompilerGenerated]
		public int get_BuildingProtectionValue() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public LocalizedString get_Info() { }

		[CompilerGenerated]
		public DescriptionState get_State() { }

		[CompilerGenerated]
		public LocalizedString get_Title() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(DescriptionProtection left, DescriptionProtection right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(DescriptionProtection left, DescriptionProtection right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_AdditionalProtection(LocalizedString value) { }

		[CompilerGenerated]
		public void set_BasicProtection(LocalizedString value) { }

		[CompilerGenerated]
		public void set_Block(DefenseBlockPrivateModel value) { }

		[CompilerGenerated]
		public void set_BuildingProtection(LocalizedString value) { }

		[CompilerGenerated]
		public void set_BuildingProtectionValue(int value) { }

		[CompilerGenerated]
		public void set_Info(LocalizedString value) { }

		[CompilerGenerated]
		public void set_State(DescriptionState value) { }

		[CompilerGenerated]
		public void set_Title(LocalizedString value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal enum DescriptionState : int
	{
		Default = 0,
		White = 1,
	}

	internal class Stats : TooltipMiniContext, IEquatable<Stats>
	{
		[CompilerGenerated]
		private readonly LocalizedString <TitleLabel>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly LocalizedString <DescriptionLabel>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly DescriptionState <State>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"statName", "statValue"})]
		private readonly List<ValueTuple`2<LocalizedString, String>> <StatsInfo>k__BackingField; //Field offset: 0x28

		public LocalizedString DescriptionLabel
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

		public DescriptionState State
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"statName", "statValue"})]
		public List<ValueTuple`2<LocalizedString, String>> StatsInfo
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString TitleLabel
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Stats(LocalizedString TitleLabel, LocalizedString DescriptionLabel, DescriptionState State, List<ValueTuple`2<LocalizedString, String>> StatsInfo) { }

		[CompilerGenerated]
		protected Stats(Stats original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TooltipMiniContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString TitleLabel, out LocalizedString DescriptionLabel, out DescriptionState State, out List<ValueTuple`2<LocalizedString, String>>& StatsInfo) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Stats other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TooltipMiniContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public LocalizedString get_DescriptionLabel() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public DescriptionState get_State() { }

		[CompilerGenerated]
		public List<ValueTuple`2<LocalizedString, String>> get_StatsInfo() { }

		[CompilerGenerated]
		public LocalizedString get_TitleLabel() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Stats left, Stats right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Stats left, Stats right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_DescriptionLabel(LocalizedString value) { }

		[CompilerGenerated]
		public void set_State(DescriptionState value) { }

		[CompilerGenerated]
		public void set_StatsInfo(List<ValueTuple`2<LocalizedString, String>> value) { }

		[CompilerGenerated]
		public void set_TitleLabel(LocalizedString value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class TripleDescriptionLabels : TooltipMiniContext, IEquatable<TripleDescriptionLabels>
	{
		[CompilerGenerated]
		private readonly LocalizedString <Title>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		private readonly ValueTuple<String, String, Boolean>[] <Descriptions>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly LocalizedString <Title2>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		private readonly ValueTuple<String, String, Boolean>[] <Descriptions2>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly LocalizedString <Title3>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		private readonly ValueTuple<String, String, Boolean>[] <Descriptions3>k__BackingField; //Field offset: 0x38

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		public ValueTuple<String, String, Boolean>[] Descriptions
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		public ValueTuple<String, String, Boolean>[] Descriptions2
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"leftDescription", "rightDescription", "isEnable"})]
		public ValueTuple<String, String, Boolean>[] Descriptions3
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

		public LocalizedString Title
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString Title2
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString Title3
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public TripleDescriptionLabels(LocalizedString Title, ValueTuple<String, String, Boolean>[] Descriptions, LocalizedString Title2, ValueTuple<String, String, Boolean>[] Descriptions2, LocalizedString Title3, ValueTuple<String, String, Boolean>[] Descriptions3) { }

		[CompilerGenerated]
		protected TripleDescriptionLabels(TripleDescriptionLabels original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TooltipMiniContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Title, out ValueTuple<String, String, Boolean>[]& Descriptions, out LocalizedString Title2, out ValueTuple<String, String, Boolean>[]& Descriptions2, out LocalizedString Title3, out ValueTuple<String, String, Boolean>[]& Descriptions3) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(TripleDescriptionLabels other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TooltipMiniContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public ValueTuple<String, String, Boolean>[] get_Descriptions() { }

		[CompilerGenerated]
		public ValueTuple<String, String, Boolean>[] get_Descriptions2() { }

		[CompilerGenerated]
		public ValueTuple<String, String, Boolean>[] get_Descriptions3() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public LocalizedString get_Title() { }

		[CompilerGenerated]
		public LocalizedString get_Title2() { }

		[CompilerGenerated]
		public LocalizedString get_Title3() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(TripleDescriptionLabels left, TripleDescriptionLabels right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(TripleDescriptionLabels left, TripleDescriptionLabels right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Descriptions(ValueTuple<String, String, Boolean>[] value) { }

		[CompilerGenerated]
		public void set_Descriptions2(ValueTuple<String, String, Boolean>[] value) { }

		[CompilerGenerated]
		public void set_Descriptions3(ValueTuple<String, String, Boolean>[] value) { }

		[CompilerGenerated]
		public void set_Title(LocalizedString value) { }

		[CompilerGenerated]
		public void set_Title2(LocalizedString value) { }

		[CompilerGenerated]
		public void set_Title3(LocalizedString value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class TwoDescription : TooltipMiniContext, IEquatable<TwoDescription>
	{
		[CompilerGenerated]
		private readonly LocalizedString <Title>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly LocalizedString <Desc>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly DescriptionState <State>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly LocalizedString <Desc2>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private readonly DescriptionState <State2>k__BackingField; //Field offset: 0x30

		public LocalizedString Desc
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LocalizedString Desc2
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

		public DescriptionState State
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public DescriptionState State2
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public LocalizedString Title
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public TwoDescription(LocalizedString Title, LocalizedString Desc, DescriptionState State, LocalizedString Desc2, DescriptionState State2) { }

		[CompilerGenerated]
		protected TwoDescription(TwoDescription original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TooltipMiniContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Title, out LocalizedString Desc, out DescriptionState State, out LocalizedString Desc2, out DescriptionState State2) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(TwoDescription other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TooltipMiniContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		public LocalizedString get_Desc() { }

		[CompilerGenerated]
		public LocalizedString get_Desc2() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public DescriptionState get_State() { }

		[CompilerGenerated]
		public DescriptionState get_State2() { }

		[CompilerGenerated]
		public LocalizedString get_Title() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(TwoDescription left, TwoDescription right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(TwoDescription left, TwoDescription right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Desc(LocalizedString value) { }

		[CompilerGenerated]
		public void set_Desc2(LocalizedString value) { }

		[CompilerGenerated]
		public void set_State(DescriptionState value) { }

		[CompilerGenerated]
		public void set_State2(DescriptionState value) { }

		[CompilerGenerated]
		public void set_Title(LocalizedString value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected TooltipMiniContext(TooltipMiniContext original) { }

	protected TooltipMiniContext() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract TooltipMiniContext <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TooltipMiniContext other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TooltipMiniContext left, TooltipMiniContext right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TooltipMiniContext left, TooltipMiniContext right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

