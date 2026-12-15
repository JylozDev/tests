namespace Epic.OnlineServices.RTCAudio;

internal struct AddNotifyAudioBeforeRenderOptionsInternal : ISettable<AddNotifyAudioBeforeRenderOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private int m_UnmixedAudio; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref AddNotifyAudioBeforeRenderOptions other) { }

}

