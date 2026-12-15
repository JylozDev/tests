namespace Models.Timeline;

public static class TimelineDelegates
{
	internal sealed class CalculateErrorType : MulticastDelegate
	{

		public CalculateErrorType`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(in T first, in T second, AsyncCallback callback, object object) { }

		public override TimelineErrorType EndInvoke(in T first, in T second, IAsyncResult result) { }

		public override TimelineErrorType Invoke(in T first, in T second) { }

	}

	internal sealed class CastToPhysicsBodyData : MulticastDelegate
	{

		public CastToPhysicsBodyData`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(in T data, AsyncCallback callback, object object) { }

		public override PhysicsBodyTimelineData EndInvoke(in T data, IAsyncResult result) { }

		public override PhysicsBodyTimelineData Invoke(in T data) { }

	}

	internal sealed class ErrorCorrectionInterpolation : MulticastDelegate
	{

		public ErrorCorrectionInterpolation`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(in T errorData, in T correctData, float t, out T result, AsyncCallback callback, object object) { }

		public override void EndInvoke(in T errorData, in T correctData, out T result, IAsyncResult __result) { }

		public override void Invoke(in T errorData, in T correctData, float t, out T result) { }

	}

	internal sealed class Interpolation : MulticastDelegate
	{

		public Interpolation`1(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(in T source, in T target, float t, out T result, AsyncCallback callback, object object) { }

		public override void EndInvoke(in T source, in T target, out T result, IAsyncResult __result) { }

		public override void Invoke(in T source, in T target, float t, out T result) { }

	}


}

