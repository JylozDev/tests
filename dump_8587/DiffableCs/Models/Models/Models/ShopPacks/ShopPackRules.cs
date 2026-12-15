namespace Models.Models.ShopPacks;

public static class ShopPackRules
{

	public static int CalculateCompensation(ShopPackDescription pack, ShopPackOwnershipModel ownership) { }

	public static bool CanGrant(ShopPackDescription pack, ShopPackOwnershipModel ownership) { }

	public static bool ContainsSkin(ShopPackDescription pack, IEnumItem skin) { }

	public static int GetPrice(ShopPackDescription pack, bool isFeatured, int featuredPrice) { }

	public static bool HasAnythingToGrant(ShopPackDescription pack, ShopPackOwnershipModel ownership) { }

	public static bool IsAvailableOutsideRotation(ShopPackDescription pack, long now) { }

	public static bool IsPackSkin(IEnumItem skin) { }

}

