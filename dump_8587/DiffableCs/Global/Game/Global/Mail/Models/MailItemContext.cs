namespace Game.Global.Mail.Models;

public abstract class MailItemContext : IEquatable<MailItemContext>
{
	internal class BagSkin : MailItemContext, IEquatable<BagSkin>
	{
		[CompilerGenerated]
		private readonly CharacterBagDescription <Description>k__BackingField; //Field offset: 0x10

		public CharacterBagDescription Description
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

		public BagSkin(CharacterBagDescription Description) { }

		[CompilerGenerated]
		protected BagSkin(BagSkin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CharacterBagDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BagSkin other) { }

		[CompilerGenerated]
		public CharacterBagDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BagSkin left, BagSkin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BagSkin left, BagSkin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(CharacterBagDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class BodySkin : MailItemContext, IEquatable<BodySkin>
	{
		[CompilerGenerated]
		private readonly CharacterBodyDescription <Description>k__BackingField; //Field offset: 0x10

		public CharacterBodyDescription Description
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

		public BodySkin(CharacterBodyDescription Description) { }

		[CompilerGenerated]
		protected BodySkin(BodySkin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CharacterBodyDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BodySkin other) { }

		[CompilerGenerated]
		public CharacterBodyDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BodySkin left, BodySkin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BodySkin left, BodySkin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(CharacterBodyDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class CarSkin : MailItemContext, IEquatable<CarSkin>
	{
		[CompilerGenerated]
		private readonly CarDescription <Description>k__BackingField; //Field offset: 0x10

		public CarDescription Description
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

		public CarSkin(CarDescription Description) { }

		[CompilerGenerated]
		protected CarSkin(CarSkin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CarDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CarSkin other) { }

		[CompilerGenerated]
		public CarDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CarSkin left, CarSkin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CarSkin left, CarSkin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(CarDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class Cash : MailItemContext, IEquatable<Cash>
	{
		[Nullable(0)]
		private readonly MailModel _mailModel; //Field offset: 0x10

		public int Amount
		{
			 get { } //Length: 29
		}

		public int ClaimedAmount
		{
			 get { } //Length: 29
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public Cash(MailModel mailModel) { }

		[CompilerGenerated]
		protected Cash(Cash original) { }

		[CompilerGenerated]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Cash other) { }

		public int get_Amount() { }

		public int get_ClaimedAmount() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Cash left, Cash right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Cash left, Cash right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class Coins : MailItemContext, IEquatable<Coins>
	{
		[Nullable(0)]
		private readonly MailModel _mailModel; //Field offset: 0x10

		public int Amount
		{
			 get { } //Length: 29
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public bool IsClaimed
		{
			 get { } //Length: 29
		}

		[NullableContext(0)]
		public Coins(MailModel mailModel) { }

		[CompilerGenerated]
		protected Coins(Coins original) { }

		[CompilerGenerated]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Coins other) { }

		public int get_Amount() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		public bool get_IsClaimed() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Coins left, Coins right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Coins left, Coins right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	internal class Crypto : MailItemContext, IEquatable<Crypto>
	{
		[Nullable(0)]
		private readonly MailModel _mailModel; //Field offset: 0x10

		public int Amount
		{
			 get { } //Length: 29
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public bool IsClaimed
		{
			 get { } //Length: 29
		}

		[NullableContext(0)]
		public Crypto(MailModel mailModel) { }

		[CompilerGenerated]
		protected Crypto(Crypto original) { }

		[CompilerGenerated]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Crypto other) { }

		public int get_Amount() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		public bool get_IsClaimed() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Crypto left, Crypto right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Crypto left, Crypto right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	internal class FBodySkin : MailItemContext, IEquatable<FBodySkin>
	{
		[CompilerGenerated]
		private readonly CharacterFBodyDescription <Description>k__BackingField; //Field offset: 0x10

		public CharacterFBodyDescription Description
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

		public FBodySkin(CharacterFBodyDescription Description) { }

		[CompilerGenerated]
		protected FBodySkin(FBodySkin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CharacterFBodyDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(FBodySkin other) { }

		[CompilerGenerated]
		public CharacterFBodyDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(FBodySkin left, FBodySkin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(FBodySkin left, FBodySkin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(CharacterFBodyDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class HelicopterSkin : MailItemContext, IEquatable<HelicopterSkin>
	{
		[CompilerGenerated]
		private readonly HelicopterDescription <Description>k__BackingField; //Field offset: 0x10

		public HelicopterDescription Description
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

		public HelicopterSkin(HelicopterDescription Description) { }

		[CompilerGenerated]
		protected HelicopterSkin(HelicopterSkin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out HelicopterDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(HelicopterSkin other) { }

		[CompilerGenerated]
		public HelicopterDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(HelicopterSkin left, HelicopterSkin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(HelicopterSkin left, HelicopterSkin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(HelicopterDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class Item : MailItemContext, IEquatable<Item>
	{
		private readonly MailAttachmentItemsModel _itemsModel; //Field offset: 0x10
		private readonly int _index; //Field offset: 0x18

		public int Amount
		{
			 get { } //Length: 36
		}

		public int ClaimedAmount
		{
			 get { } //Length: 36
		}

		public InventoryItemDescription Description
		{
			 get { } //Length: 36
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public Item(MailAttachmentItemsModel itemsModel, int index) { }

		[CompilerGenerated]
		protected Item(Item original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Item other) { }

		public int get_Amount() { }

		public int get_ClaimedAmount() { }

		public InventoryItemDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Item left, Item right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Item left, Item right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class KeychainSkin : MailItemContext, IEquatable<KeychainSkin>
	{
		[CompilerGenerated]
		private readonly CharacterKeychainDescription <Description>k__BackingField; //Field offset: 0x10

		public CharacterKeychainDescription Description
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

		public KeychainSkin(CharacterKeychainDescription Description) { }

		[CompilerGenerated]
		protected KeychainSkin(KeychainSkin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CharacterKeychainDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(KeychainSkin other) { }

		[CompilerGenerated]
		public CharacterKeychainDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(KeychainSkin left, KeychainSkin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(KeychainSkin left, KeychainSkin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(CharacterKeychainDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class MaskSkin : MailItemContext, IEquatable<MaskSkin>
	{
		[CompilerGenerated]
		private readonly CharacterMaskDescription <Description>k__BackingField; //Field offset: 0x10

		public CharacterMaskDescription Description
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

		public MaskSkin(CharacterMaskDescription Description) { }

		[CompilerGenerated]
		protected MaskSkin(MaskSkin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out CharacterMaskDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(MaskSkin other) { }

		[CompilerGenerated]
		public CharacterMaskDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(MaskSkin left, MaskSkin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(MaskSkin left, MaskSkin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(CharacterMaskDescription value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	internal class WeaponSkin : MailItemContext, IEquatable<WeaponSkin>
	{
		[CompilerGenerated]
		private readonly WeaponSkinDescription <Description>k__BackingField; //Field offset: 0x10

		public WeaponSkinDescription Description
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

		public WeaponSkin(WeaponSkinDescription Description) { }

		[CompilerGenerated]
		protected WeaponSkin(WeaponSkin original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual MailItemContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out WeaponSkinDescription Description) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(MailItemContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(WeaponSkin other) { }

		[CompilerGenerated]
		public WeaponSkinDescription get_Description() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(WeaponSkin left, WeaponSkin right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(WeaponSkin left, WeaponSkin right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Description(WeaponSkinDescription value) { }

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
	protected MailItemContext(MailItemContext original) { }

	protected MailItemContext() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public abstract MailItemContext <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MailItemContext other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MailItemContext left, MailItemContext right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MailItemContext left, MailItemContext right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

