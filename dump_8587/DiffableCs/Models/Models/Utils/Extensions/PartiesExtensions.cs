namespace Models.Utils.Extensions;

[Extension]
public static class PartiesExtensions
{
	public const int PartySizeWhenNotInParty = 1; //Field offset: 0x0

	[Extension]
	public static int GetPartySize(IParties parties, int entityId) { }

	[Extension]
	public static bool IsSameParty(IParties parties, int entityId1, int entityId2) { }

	[Extension]
	public static bool IsVehicleHeldByParty(IParties parties, int characterEntityId, VehicleModel vehicle) { }

}

