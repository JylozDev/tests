namespace Models.Models.RealmsListSerializer;

public static class RealmsListReadSerializer
{

	public static bool TryRead(Byte[] bytes, ref RegionRealmsListItem[] realms, out int realmsCount) { }

	private static bool TryReadRealm(IBinaryReadStream stream, ref RegionRealmsListItem realm) { }

}

