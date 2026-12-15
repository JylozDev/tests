namespace Epic.OnlineServices.Leaderboards;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryLeaderboardRanksCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryLeaderboardRanksCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data) { }

}

