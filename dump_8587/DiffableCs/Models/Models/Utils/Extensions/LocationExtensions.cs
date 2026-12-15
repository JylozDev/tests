namespace Models.Utils.Extensions;

[Extension]
public static class LocationExtensions
{

	[Extension]
	public static ComputedLocationDescription GetComputedLocation(LocationDescription location) { }

	[Extension]
	public static ComputedLocationDescription GetComputedLocation(LocationDescription location, ComputedReferences computedReferences) { }

	[Extension]
	public static bool TryGetAccessEntityByLockedEntityId(LocationDescription location, int entityId, out LocationAccessEntityDescription locationAccessEntityDescription) { }

	[Extension]
	public static bool TryGetBuildingByAccessEntity(LocationDescription location, LocationAccessEntityDescription locationAccessEntityDescription, out LocationBuildingDescription locationBuildingDescription) { }

}

