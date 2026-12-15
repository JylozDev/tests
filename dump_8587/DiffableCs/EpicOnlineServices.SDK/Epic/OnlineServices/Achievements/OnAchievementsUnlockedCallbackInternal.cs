namespace Epic.OnlineServices.Achievements;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAchievementsUnlockedCallbackInternal : MulticastDelegate
{

	public OnAchievementsUnlockedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnAchievementsUnlockedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnAchievementsUnlockedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnAchievementsUnlockedCallbackInfoInternal data) { }

}

