namespace Epic.OnlineServices.Achievements;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUnlockAchievementsCompleteCallbackInternal : MulticastDelegate
{

	public OnUnlockAchievementsCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnUnlockAchievementsCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnUnlockAchievementsCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnUnlockAchievementsCompleteCallbackInfoInternal data) { }

}

