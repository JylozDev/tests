namespace Epic.OnlineServices.Achievements;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryPlayerAchievementsCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryPlayerAchievementsCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnQueryPlayerAchievementsCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnQueryPlayerAchievementsCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnQueryPlayerAchievementsCompleteCallbackInfoInternal data) { }

}

