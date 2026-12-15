namespace Game.Battle.Map;

public static class PointerMapRule
{

	public static ValueTuple<MapMarkerBehavior, MapInfoPanelBehavior> GetBehaviorOnMapClick(MapPoint mapPoint, MapDialogModel mapDialogModel) { }

	public static MapInfoPanelBehavior MapLeftClick(MapPoint mapPoint, MapDialogModel mapDialogModel) { }

	public static MapMarkerBehavior MapSetMarkerClick(MapPoint mapPoint, IBuildingMapMarkerModel previousBuilding) { }

}

