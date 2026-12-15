namespace Game.Global.UI.SkinCenter;

[Nullable(0)]
[NullableContext(1)]
public abstract class SkinCenterTab : IEquatable<SkinCenterTab>
{
	[Nullable(0)]
	internal class BattlePassRewards : SkinCenterTab, IEquatable<BattlePassRewards>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected BattlePassRewards(BattlePassRewards original) { }

		public BattlePassRewards() { }

		[CompilerGenerated]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BattlePassRewards other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BattlePassRewards left, BattlePassRewards right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BattlePassRewards left, BattlePassRewards right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Car : SkinCenterTab, IEquatable<Car>
	{
		[CompilerGenerated]
		private readonly CarSlotDescription <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public CarSlotDescription Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Car(CarSlotDescription Value) { }

		[CompilerGenerated]
		protected Car(Car original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CarSlotDescription Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Car other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public CarSlotDescription get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Car left, Car right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Car left, Car right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(CarSlotDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Character : SkinCenterTab, IEquatable<Character>
	{
		[CompilerGenerated]
		private readonly CharacterTabDescription <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public CharacterTabDescription Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Character(CharacterTabDescription Value) { }

		[CompilerGenerated]
		protected Character(Character original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CharacterTabDescription Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Character other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public CharacterTabDescription get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Character left, Character right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Character left, Character right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(CharacterTabDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class CharacterWithColor : SkinCenterTab, IEquatable<CharacterWithColor>
	{
		[CompilerGenerated]
		private readonly CharacterTabDescription <Tab>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly CharacterColorType <Type>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public CharacterTabDescription Tab
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public CharacterColorType Type
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public CharacterWithColor(CharacterTabDescription Tab, CharacterColorType Type) { }

		[CompilerGenerated]
		protected CharacterWithColor(CharacterWithColor original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CharacterTabDescription Tab, out CharacterColorType Type) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CharacterWithColor other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public CharacterTabDescription get_Tab() { }

		[CompilerGenerated]
		public CharacterColorType get_Type() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CharacterWithColor left, CharacterWithColor right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CharacterWithColor left, CharacterWithColor right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Tab(CharacterTabDescription value) { }

		[CompilerGenerated]
		public void set_Type(CharacterColorType value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class CharacterWithTattoo : Character, IEquatable<CharacterWithTattoo>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public CharacterWithTattoo(CharacterTabDescription Value) { }

		[CompilerGenerated]
		protected CharacterWithTattoo(CharacterWithTattoo original) { }

		[CompilerGenerated]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out CharacterTabDescription Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Character other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CharacterWithTattoo other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CharacterWithTattoo left, CharacterWithTattoo right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CharacterWithTattoo left, CharacterWithTattoo right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class CryptoCoins : SkinCenterTab, IEquatable<CryptoCoins>
	{
		[CompilerGenerated]
		private readonly int <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int Value
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public CryptoCoins(int Value) { }

		[CompilerGenerated]
		protected CryptoCoins(CryptoCoins original) { }

		[CompilerGenerated]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CryptoCoins other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CryptoCoins left, CryptoCoins right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CryptoCoins left, CryptoCoins right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Emotion : SkinCenterTab, IEquatable<Emotion>
	{
		[CompilerGenerated]
		private readonly EmotionSlotDescription <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public EmotionSlotDescription Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Emotion(EmotionSlotDescription Value) { }

		[CompilerGenerated]
		protected Emotion(Emotion original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out EmotionSlotDescription Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Emotion other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public EmotionSlotDescription get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Emotion left, Emotion right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Emotion left, Emotion right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(EmotionSlotDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Helicopter : SkinCenterTab, IEquatable<Helicopter>
	{
		[CompilerGenerated]
		private readonly HelicopterSlotDescription <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public HelicopterSlotDescription Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Helicopter(HelicopterSlotDescription Value) { }

		[CompilerGenerated]
		protected Helicopter(Helicopter original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out HelicopterSlotDescription Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Helicopter other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public HelicopterSlotDescription get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Helicopter left, Helicopter right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Helicopter left, Helicopter right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(HelicopterSlotDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class InventoryItem : SkinCenterTab, IEquatable<InventoryItem>
	{

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected InventoryItem(InventoryItem original) { }

		public InventoryItem() { }

		[CompilerGenerated]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(InventoryItem other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(InventoryItem left, InventoryItem right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(InventoryItem left, InventoryItem right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class Navigation : SkinCenterTab, IEquatable<Navigation>
	{
		[CompilerGenerated]
		private readonly SkinCenterNavigationTabs <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public SkinCenterNavigationTabs Value
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Navigation(SkinCenterNavigationTabs Value) { }

		[CompilerGenerated]
		protected Navigation(Navigation original) { }

		[CompilerGenerated]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out SkinCenterNavigationTabs Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Navigation other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public SkinCenterNavigationTabs get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Navigation left, Navigation right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Navigation left, Navigation right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(SkinCenterNavigationTabs value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Pack : SkinCenterTab, IEquatable<Pack>
	{
		[CompilerGenerated]
		private readonly ShopPackDescription <Value>k__BackingField; //Field offset: 0x10

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public ShopPackDescription Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Pack(ShopPackDescription Value) { }

		[CompilerGenerated]
		protected Pack(Pack original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out ShopPackDescription Value) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Pack other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public ShopPackDescription get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Pack left, Pack right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Pack left, Pack right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Value(ShopPackDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Weapon : SkinCenterTab, IEquatable<Weapon>
	{
		[CompilerGenerated]
		private readonly WeaponBaseDescription <Value>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly int <Index>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 1924
		}

		public int Index
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public WeaponBaseDescription Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Weapon(WeaponBaseDescription Value, int Index) { }

		[CompilerGenerated]
		protected Weapon(Weapon original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual SkinCenterTab <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out WeaponBaseDescription Value, out int Index) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(SkinCenterTab other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Weapon other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_Index() { }

		[CompilerGenerated]
		public WeaponBaseDescription get_Value() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Weapon left, Weapon right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Weapon left, Weapon right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Index(int value) { }

		[CompilerGenerated]
		public void set_Value(WeaponBaseDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}


	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected SkinCenterTab(SkinCenterTab original) { }

	protected SkinCenterTab() { }

	[CompilerGenerated]
	public abstract SkinCenterTab <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SkinCenterTab other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SkinCenterTab left, SkinCenterTab right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SkinCenterTab left, SkinCenterTab right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

