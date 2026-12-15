namespace Models.Models.Mail;

public class MailModel
{
	private readonly MailData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly MailAttachmentSkinsModel<CharacterBodyDescription> <Bodies>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly MailAttachmentSkinsModel<CharacterFBodyDescription> <FBodies>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly MailAttachmentSkinsModel<CharacterBagDescription> <Bags>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly MailAttachmentSkinsModel<CharacterMaskDescription> <Masks>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly MailAttachmentSkinsModel<CharacterKeychainDescription> <Keychains>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly MailAttachmentSkinsModel<CarDescription> <Cars>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly MailAttachmentSkinsModel<HelicopterDescription> <Helicopters>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly MailAttachmentSkinsModel<WeaponSkinDescription> <WeaponSkins>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly MailAttachmentItemsModel <Items>k__BackingField; //Field offset: 0x60

	public MailAttachmentSkinsModel<CharacterBagDescription> Bags
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailAttachmentSkinsModel<CharacterBodyDescription> Bodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailAttachmentSkinsModel<CarDescription> Cars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CashAmount
	{
		 get { } //Length: 79
	}

	public int ClaimedCashAmount
	{
		 get { } //Length: 79
	}

	public int CoinsAmount
	{
		 get { } //Length: 79
	}

	public int CryptoCoinsAmount
	{
		 get { } //Length: 79
	}

	public MailDescription Description
	{
		 get { } //Length: 195
	}

	public MailAttachmentSkinsModel<CharacterFBodyDescription> FBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailAttachmentSkinsModel<HelicopterDescription> Helicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsCoinsClaimed
	{
		 get { } //Length: 79
	}

	public bool IsCryptoCoinsClaimed
	{
		 get { } //Length: 79
	}

	public bool IsRead
	{
		 get { } //Length: 79
	}

	public MailAttachmentItemsModel Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailAttachmentSkinsModel<CharacterKeychainDescription> Keychains
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailAttachmentSkinsModel<CharacterMaskDescription> Masks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ReceivedTs
	{
		 get { } //Length: 79
	}

	public MailAttachmentSkinsModel<WeaponSkinDescription> WeaponSkins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailModel(int id, MailData data) { }

	public void ClaimCash(int amount) { }

	[CompilerGenerated]
	public MailAttachmentSkinsModel<CharacterBagDescription> get_Bags() { }

	[CompilerGenerated]
	public MailAttachmentSkinsModel<CharacterBodyDescription> get_Bodies() { }

	[CompilerGenerated]
	public MailAttachmentSkinsModel<CarDescription> get_Cars() { }

	public int get_CashAmount() { }

	public int get_ClaimedCashAmount() { }

	public int get_CoinsAmount() { }

	public int get_CryptoCoinsAmount() { }

	public MailDescription get_Description() { }

	[CompilerGenerated]
	public MailAttachmentSkinsModel<CharacterFBodyDescription> get_FBodies() { }

	[CompilerGenerated]
	public MailAttachmentSkinsModel<HelicopterDescription> get_Helicopters() { }

	[CompilerGenerated]
	public int get_Id() { }

	public bool get_IsCoinsClaimed() { }

	public bool get_IsCryptoCoinsClaimed() { }

	public bool get_IsRead() { }

	[CompilerGenerated]
	public MailAttachmentItemsModel get_Items() { }

	[CompilerGenerated]
	public MailAttachmentSkinsModel<CharacterKeychainDescription> get_Keychains() { }

	[CompilerGenerated]
	public MailAttachmentSkinsModel<CharacterMaskDescription> get_Masks() { }

	public long get_ReceivedTs() { }

	[CompilerGenerated]
	public MailAttachmentSkinsModel<WeaponSkinDescription> get_WeaponSkins() { }

	public void MarkCoinsClaimed() { }

	public void MarkCryptoCoinsClaimed() { }

	public void MarkRead() { }

	public void Set(MailDescription description, long receivedTs, MailAttachments attachments) { }

}

