namespace Epic.OnlineServices.RTCAudio;

internal struct AudioBufferInternal : IGettable<AudioBuffer>, ISettable<AudioBuffer>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Frames; //Field offset: 0x8
	private uint m_FramesCount; //Field offset: 0x10
	private uint m_SampleRate; //Field offset: 0x14
	private uint m_Channels; //Field offset: 0x18

	public override void Dispose() { }

	public override void Get(out AudioBuffer other) { }

	public override void Set(ref AudioBuffer other) { }

}

