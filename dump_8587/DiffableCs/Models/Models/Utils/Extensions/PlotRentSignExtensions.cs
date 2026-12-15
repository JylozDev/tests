namespace Models.Utils.Extensions;

public static class PlotRentSignExtensions
{

	private static OrientedPoint GetPlotSpotPoint(int spotIndex, LocationPlotSpotsModel locationPlotSpotsModel) { }

	public static Vector3 GetRentSignPosition(int spotIndex, LocationPlotSpotsModel locationPlotSpotsModel) { }

	public static Vector3 GetRentSignPosition(OrientedPoint spotPoint) { }

	public static Vector3 GetRentSignPosition(Vector3 plotPosition, Quaternion plotOrientation) { }

	public static ValueTuple<Vector3, Quaternion> GetRentSignPositionAndOrientation(OrientedPoint spotPoint) { }

}

