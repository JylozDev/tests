namespace Epic.OnlineServices.Achievements;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAchievementsUnlockedCallbackV2Internal : MulticastDelegate
{

	public OnAchievementsUnlockedCallbackV2Internal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnAchievementsUnlockedCallbackV2InfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnAchievementsUnlockedCallbackV2InfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnAchievementsUnlockedCallbackV2InfoInternal data) { }

}

