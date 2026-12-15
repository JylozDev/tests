namespace Game.Global.Mail.Models;

[Extension]
public static class MailItemContextUtils
{

	[Extension]
	public static List<MailItemContext> BuildCashContexts(List<MailItemContext> contexts, MailModel mail, int listCapacity = 2147483647) { }

	private static ITooltipContext BuildCashTooltipContext(GlobalScreenContent globalScreenContent) { }

	private static ITooltipContext BuildCurrencyTooltipContext(MailCurrencyTooltipDescription tooltip, RarityItem rarity) { }

	[Extension]
	public static List<MailItemContext> BuildItemsContexts(List<MailItemContext> contexts, MailModel mail, int listCapacity = 2147483647) { }

	[Extension]
	public static List<MailItemContext> BuildSkinsContexts(List<MailItemContext> contexts, MailModel mail, int listCapacity = 2147483647) { }

	private static ITooltipContext BuildSkinTooltipContext(MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static ulong ComputeClaimedMask(List<MailItemContext> contexts, SkinCenterModel skinCenterModel) { }

	[Extension]
	public static ITooltipContext GetCurrencyTooltipContext(MailItemContext context, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static Sprite GetIcon(MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static PaletteColor GetIconColor(MailItemContext context, MailViewDescriptions mailViewDescriptions) { }

	[Extension]
	public static IconSizeState GetIconSize(MailItemContext context) { }

	[Extension]
	public static bool GetIsClaimed(MailItemContext context, SkinCenterModel skinCenterModel) { }

	[Extension]
	public static SizeState GetItemSize(MailItemContext context) { }

	[Extension]
	public static ITooltipContext GetItemTooltipContext(MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static RarityItem GetRarity(MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent) { }

	private static ISkinCenterCellViewDescription GetSkinCell(MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent) { }

}

