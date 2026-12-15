namespace Game.Global.SkinCenter.UI;

[Extension]
public static class SkinCenterShopPacksExtensions
{
	private static readonly Vector3[] _worldCorners; //Field offset: 0x0

	private static SkinCenterShopPacksExtensions() { }

	public static void AlignScrollContent(ScrollRect scrollRect, Transform itemsContainer, int selectedIndex, float padding) { }

	public static void AlignScrollContent(ScrollRect scrollRect) { }

	[Extension]
	public static bool CanDisplaySkin(SkinCenterShopPacksModel model, IEnumItem skin, bool isOwned, out bool needPack) { }

	[Extension]
	public static int GetCryptoCoinsPrice(SkinCenterShopPacksModel model, ShopPackDescription description) { }

	[Extension]
	public static long GetEndTs(SkinCenterShopPacksModel model, ShopPackDescription description) { }

	[Extension]
	public static Vector2 GetPackPreviewItemSize(ISkinCenterItemContext context, SkinCenterShopPacksViewDescriptions viewDescriptions) { }

	private static float GetSelectedItemScrollPosition(RectTransform content, Transform itemsContainer, int selectedIndex, float viewportWidth, float padding) { }

	public static TimeSpan GetTimeLeft(long endTs, long now) { }

	[Extension]
	public static ShopPackTimerState GetTimerState(SkinCenterShopPacksViewDescriptions viewDescriptions, long endTs, long now) { }

	[Extension]
	public static bool HasActiveTimer(ShopPackDescription description) { }

	[Extension]
	public static bool IsFeatured(SkinCenterShopPacksModel model, ShopPackDescription description) { }

	[Extension]
	public static bool IsPackSkin(ITemporaryIdentified model, string id) { }

	[Extension]
	public static bool IsPurchased(ShopPackDescription description, ShopPackOwnershipModel ownership) { }

	[Extension]
	public static bool IsRectanglePackPreviewItem(ISkinCenterItemContext context) { }

	public static void ResetScrollPosition(ScrollRect scrollRect) { }

	public static void SetScrollContentSize(ScrollRect scrollRect, Transform itemsContainer, Vector2 size) { }

	public static void SetScrollContentWidth(ScrollRect scrollRect, Transform itemsContainer) { }

	[Extension]
	public static bool TryGetAvailablePack(SkinCenterShopPacksModel model, IEnumItem skin, out ShopPackDescription pack) { }

}

