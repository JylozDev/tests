namespace Epic.OnlineServices.RTCAudio;

public sealed class OnParticipantUpdatedCallback : MulticastDelegate
{

	public OnParticipantUpdatedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ParticipantUpdatedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref ParticipantUpdatedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref ParticipantUpdatedCallbackInfo data) { }

}

