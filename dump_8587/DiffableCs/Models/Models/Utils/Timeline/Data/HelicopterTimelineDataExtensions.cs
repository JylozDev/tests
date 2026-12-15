namespace Models.Utils.Timeline.Data;

public static class HelicopterTimelineDataExtensions
{
	public static readonly Interpolation<HelicopterTimelineData> InterpolationFunc; //Field offset: 0x0
	public static readonly ErrorCorrectionInterpolation<HelicopterTimelineData> ErrorCorrectionInterpolationFunc; //Field offset: 0x8
	public static readonly CastToPhysicsBodyData<HelicopterTimelineData> CastToPhysicsBodyDataFunc; //Field offset: 0x10

	private static HelicopterTimelineDataExtensions() { }

	private static PhysicsBodyTimelineData CastToPhysicsBodyData(in HelicopterTimelineData data) { }

	private static void ErrorCorrectionInterpolation(in HelicopterTimelineData errorData, in HelicopterTimelineData correctData, float t, out HelicopterTimelineData result) { }

	private static void Interpolation(in HelicopterTimelineData from, in HelicopterTimelineData to, float t, out HelicopterTimelineData result) { }

}

