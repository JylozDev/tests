namespace Models.Models.Mail;

public class MailAttachments
{
	[CompilerGenerated]
	private readonly int <CryptoCoinsAmount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <CoinsAmount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <CashAmount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HashSet<CharacterBodyDescription> <Bodies>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HashSet<CharacterFBodyDescription> <FBodies>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HashSet<CharacterBagDescription> <Bags>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly HashSet<CharacterMaskDescription> <Masks>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly HashSet<CharacterKeychainDescription> <Keychains>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly HashSet<CarDescription> <Cars>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly HashSet<HelicopterDescription> <Helicopters>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly HashSet<WeaponSkinDescription> <WeaponSkins>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Amount"})]
	private readonly List<ValueTuple`2<InventoryItemDescription, Int32>> <Items>k__BackingField; //Field offset: 0x60

	public HashSet<CharacterBagDescription> Bags
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<CharacterBodyDescription> Bodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<CarDescription> Cars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CryptoCoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public HashSet<CharacterFBodyDescription> FBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<HelicopterDescription> Helicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Amount"})]
	public List<ValueTuple`2<InventoryItemDescription, Int32>> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<CharacterKeychainDescription> Keychains
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<CharacterMaskDescription> Masks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<WeaponSkinDescription> WeaponSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailAttachments(int cryptoCoinsAmount, int coinsAmount, int cashAmount, HashSet<CharacterBodyDescription> bodies, HashSet<CharacterFBodyDescription> fBodies, HashSet<CharacterBagDescription> bags, HashSet<CharacterMaskDescription> masks, HashSet<CharacterKeychainDescription> keychains, HashSet<CarDescription> cars, HashSet<HelicopterDescription> helicopters, HashSet<WeaponSkinDescription> weaponSkins, List<ValueTuple`2<InventoryItemDescription, Int32>> items) { }

	[CompilerGenerated]
	public HashSet<CharacterBagDescription> get_Bags() { }

	[CompilerGenerated]
	public HashSet<CharacterBodyDescription> get_Bodies() { }

	[CompilerGenerated]
	public HashSet<CarDescription> get_Cars() { }

	[CompilerGenerated]
	public int get_CashAmount() { }

	[CompilerGenerated]
	public int get_CoinsAmount() { }

	[CompilerGenerated]
	public int get_CryptoCoinsAmount() { }

	[CompilerGenerated]
	public HashSet<CharacterFBodyDescription> get_FBodies() { }

	[CompilerGenerated]
	public HashSet<HelicopterDescription> get_Helicopters() { }

	[CompilerGenerated]
	public List<ValueTuple`2<InventoryItemDescription, Int32>> get_Items() { }

	[CompilerGenerated]
	public HashSet<CharacterKeychainDescription> get_Keychains() { }

	[CompilerGenerated]
	public HashSet<CharacterMaskDescription> get_Masks() { }

	[CompilerGenerated]
	public HashSet<WeaponSkinDescription> get_WeaponSkins() { }

}

