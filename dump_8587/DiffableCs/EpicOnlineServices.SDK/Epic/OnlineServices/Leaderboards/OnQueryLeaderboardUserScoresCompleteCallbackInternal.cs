namespace Epic.OnlineServices.Leaderboards;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryLeaderboardUserScoresCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryLeaderboardUserScoresCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal data) { }

}

