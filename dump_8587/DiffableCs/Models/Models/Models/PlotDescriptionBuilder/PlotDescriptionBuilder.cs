namespace Models.Models.PlotDescriptionBuilder;

public static class PlotDescriptionBuilder
{

	public static PlotDescription Build(IEntityIdGenerator entityIdGenerator, Vector3 position, Quaternion orientation, PlotGradeDescription plotGradeDescription) { }

	private static ArchitectTableDescription BuildArchitectTableDescription(IEntityIdGenerator entityIdGenerator, Vector3 position, Quaternion orientation, PlotSchemeDescription plotSchemeDescription) { }

	private static LocationBuildingLootDescription BuildBuildingLootDescription(IEntityIdGenerator entityIdGenerator, Vector3 plotPosition, Quaternion plotOrientation, Vector3 lootPosition) { }

	private static HashSet<Int32> BuildCompoundWallEntities(CompoundWallEntityIds compoundWallEntityIds) { }

	private static HashSet<Int32> BuildMainBuildingEntities(MainBuildingEntityIds mainBuildingEntityIds) { }

	private static IReadOnlyDictionary<Int32, OutbuildingSlotDescription> BuildOutbuildingEntities(Dictionary<OutbuildingSlotDescription, OutbuildingEntityIds> outbuildingsEntityIds) { }

	private static LocationPlotConstructionSlotDescription BuildPlotConstructionSlot(IEntityIdGenerator entityIdGenerator, Vector3 plotPosition, Quaternion plotOrientation, PlotConstructionSlotDescription plotConstructionSlot) { }

	private static OrientedPoint CalculateEnter(Vector3 plotPosition, Quaternion plotOrientation, PlotSchemeDescription plotSchemeDescription) { }

	private static IReadOnlyList<Vector3> CalculateLootTeleportOutPoints(Vector3 plotPosition, Quaternion plotOrientation, IReadOnlyList<Vector3> schemeLootTeleportOutPoints) { }

	private static OrientedPoint CalculateOrientedPoint(Vector3 plotPosition, Quaternion plotOrientation, OrientedPoint orientedPoint) { }

	private static IReadOnlyList<OrientedPoint> CalculateOrientedPoints(in Vector3 plotPosition, in Quaternion plotOrientation, IReadOnlyList<OrientedPoint> orientedPoints) { }

	private static IReadOnlyList<OrientedPoint> CalculateTeleportOutPoints(Vector3 plotPosition, Quaternion plotOrientation, IReadOnlyList<OrientedPoint> schemeTeleportOutPoints) { }

	public static ValueTuple<IReadOnlyList`1<OBB>, AABB, IReadOnlyList`1<OrientedPoint>, IReadOnlyList`1<OrientedPoint>, IReadOnlyList`1<OrientedPoint>, IReadOnlyList`1<OrientedPoint>> GetConstructGeometry(Vector3 position, Quaternion orientation, PlotSchemeDescription plotSchemeDescription) { }

}

