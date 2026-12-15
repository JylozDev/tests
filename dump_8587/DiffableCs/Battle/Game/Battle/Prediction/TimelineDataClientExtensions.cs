namespace Game.Battle.Prediction;

public static class TimelineDataClientExtensions
{
	public static readonly CalculateErrorType<CarTimelineTickData> CalculateErrorTypeForCarTickFunc; //Field offset: 0x0
	public static readonly CalculateErrorType<CarTimelineSubTickData> CalculateErrorTypeForCarSubTickFunc; //Field offset: 0x8
	public static readonly CalculateErrorType<HelicopterTimelineData> CalculateErrorTypeForHelicopterFunc; //Field offset: 0x10

	private static TimelineDataClientExtensions() { }

	private static TimelineErrorType CalculateErrorTypeForCarSubTick(in CarTimelineSubTickData first, in CarTimelineSubTickData second) { }

	private static TimelineErrorType CalculateErrorTypeForCarTick(in CarTimelineTickData first, in CarTimelineTickData second) { }

	private static TimelineErrorType CalculateErrorTypeForHelicopter(in HelicopterTimelineData first, in HelicopterTimelineData second) { }

	private static TimelineErrorType CalculateErrorTypeForPhysicsBody(in PhysicsBodyTimelineData firstPhysicsBodyData, in PhysicsBodyTimelineData secondPhysicsBodyData) { }

}

