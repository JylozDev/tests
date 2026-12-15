namespace Models.Utils.Extensions;

public static class MailExtensions
{

	public static bool CanBeClaimed(MailModel mailModel, MailAttachmentOwnedSkins ownedSkins) { }

	public static bool CanClaimCash(MailModel mailModel) { }

	public static bool CanClaimCoins(MailModel mailModel) { }

	public static bool CanClaimCryptoCoins(MailModel mailModel) { }

	public static bool CanClaimItems(MailModel mailModel) { }

	public static bool CanClaimSkins(MailModel mailModel, MailAttachmentOwnedSkins ownedSkins) { }

	public static void ClaimCoins(CoinsModel coinsModel, MailModel mailModel) { }

	public static void ClaimCryptoCoins(CoinsModel cryptoCoinsModel, MailModel mailModel) { }

	public static List<IEnumItem> ClaimSkins(MailAttachmentOwnedSkins ownedSkins, MailModel mailModel) { }

	private static void ClaimSkins(IEnumerable<T> mailSkins, IOwnedItemsModel<T> ownedSkins, List<IEnumItem> grantedSkins) { }

	public static long GetExpirationTs(MailModel mailModel) { }

	public static bool HasExpirationTime(MailDescription mailDescription) { }

	public static bool HasInventoryItemAttachments(MailModel mailModel) { }

	public static bool HasUnclaimedRealmMail(MailboxModel mailboxModel, MailAttachmentOwnedSkins ownedSkins) { }

	private static bool HasUnclaimedSkin(MailAttachmentSkinsModel<T> skins, IOwnedItemsModel<T> ownedSkins) { }

	public static bool HasUnreadOrUnclaimedMail(MailboxModel mailboxModel, MailAttachmentOwnedSkins ownedSkins) { }

	public static bool IsClaimAttachmentsAvailable(BattleCharacterModel battleCharacterModel) { }

	public static bool IsCoinsBlockedByBankAccount(MailModel mailModel, bool hasBankAccount) { }

	public static bool IsExpired(MailModel mailModel, long now) { }

}

