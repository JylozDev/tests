namespace Epic.OnlineServices.RTCAudio;

internal struct GetAudioOutputDeviceByIndexOptionsInternal : ISettable<GetAudioOutputDeviceByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_DeviceInfoIndex; //Field offset: 0x4

	public override void Dispose() { }

	public override void Set(ref GetAudioOutputDeviceByIndexOptions other) { }

}

