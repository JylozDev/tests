namespace Models.Utils.Timeline.Data;

public static class CarTimelineDataExtensions
{
	public static readonly Interpolation<CarTimelineTickData> TickInterpolationFunc; //Field offset: 0x0
	public static readonly ErrorCorrectionInterpolation<CarTimelineTickData> ErrorCorrectionTickInterpolationFunc; //Field offset: 0x8
	public static readonly Interpolation<CarTimelineSubTickData> SubTickInterpolationFunc; //Field offset: 0x10
	public static readonly ErrorCorrectionInterpolation<CarTimelineSubTickData> ErrorCorrectionSubTickInterpolationFunc; //Field offset: 0x18
	public static readonly CastToPhysicsBodyData<CarTimelineSubTickData> CastToPhysicsBodyDataFunc; //Field offset: 0x20

	private static CarTimelineDataExtensions() { }

	private static PhysicsBodyTimelineData CastToPhysicsBodyData(in CarTimelineSubTickData data) { }

	private static void ErrorCorrectionSubTickInterpolation(in CarTimelineSubTickData errorData, in CarTimelineSubTickData correctData, float t, out CarTimelineSubTickData result) { }

	private static void ErrorCorrectionTickInterpolation(in CarTimelineTickData errorData, in CarTimelineTickData correctData, float t, out CarTimelineTickData result) { }

	private static void SubTickInterpolation(in CarTimelineSubTickData from, in CarTimelineSubTickData to, float t, out CarTimelineSubTickData result) { }

	private static void TickInterpolation(in CarTimelineTickData from, in CarTimelineTickData to, float t, out CarTimelineTickData result) { }

	private static void WheelErrorCorrectionTickInterpolation(in CarWheelTimelineTickData errorData, in CarWheelTimelineTickData correctData, float t, out CarWheelTimelineTickData result) { }

	private static void WheelTickInterpolation(in CarWheelTimelineTickData from, in CarWheelTimelineTickData to, float t, out CarWheelTimelineTickData result) { }

}

