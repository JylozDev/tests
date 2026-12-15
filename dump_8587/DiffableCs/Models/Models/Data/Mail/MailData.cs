namespace Models.Data.Mail;

public class MailData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MailAttachmentItemData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal MailAttachmentItemData <.ctor>b__0_0() { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<MailDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ReceivedTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRead>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsCoinsClaimed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsCryptoCoinsClaimed>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CryptoCoinsAmount>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CoinsAmount>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CashAmount>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClaimedCashAmount>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly SetData<CharacterBodyDescription> <Bodies>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly SetData<CharacterFBodyDescription> <FBodies>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly SetData<CharacterBagDescription> <Bags>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly SetData<CharacterMaskDescription> <Masks>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly SetData<CharacterKeychainDescription> <Keychains>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly SetData<CarDescription> <Cars>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly SetData<HelicopterDescription> <Helicopters>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly SetData<WeaponSkinDescription> <WeaponSkins>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ListData<MailAttachmentItemData> <Items>k__BackingField; //Field offset: 0xA8

	public SetData<CharacterBagDescription> Bags
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<CharacterBodyDescription> Bodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<CarDescription> Cars
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> CashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> ClaimedCashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> CoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> CryptoCoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<MailDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<CharacterFBodyDescription> FBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<HelicopterDescription> Helicopters
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsCoinsClaimed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsCryptoCoinsClaimed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsRead
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ListData<MailAttachmentItemData> Items
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SetData<CharacterKeychainDescription> Keychains
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SetData<CharacterMaskDescription> Masks
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ReceivedTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<WeaponSkinDescription> WeaponSkins
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MailData() { }

	private static SetData<T> BuildSkinsSetData(int capacity, ReadOnlyEnum<T> enum) { }

	[CompilerGenerated]
	public SetData<CharacterBagDescription> get_Bags() { }

	[CompilerGenerated]
	public SetData<CharacterBodyDescription> get_Bodies() { }

	[CompilerGenerated]
	public SetData<CarDescription> get_Cars() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CashAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClaimedCashAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CoinsAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CryptoCoinsAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<MailDescription> get_Description() { }

	[CompilerGenerated]
	public SetData<CharacterFBodyDescription> get_FBodies() { }

	[CompilerGenerated]
	public SetData<HelicopterDescription> get_Helicopters() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsCoinsClaimed() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsCryptoCoinsClaimed() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRead() { }

	[CompilerGenerated]
	public ListData<MailAttachmentItemData> get_Items() { }

	[CompilerGenerated]
	public SetData<CharacterKeychainDescription> get_Keychains() { }

	[CompilerGenerated]
	public SetData<CharacterMaskDescription> get_Masks() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ReceivedTs() { }

	[CompilerGenerated]
	public SetData<WeaponSkinDescription> get_WeaponSkins() { }

}

