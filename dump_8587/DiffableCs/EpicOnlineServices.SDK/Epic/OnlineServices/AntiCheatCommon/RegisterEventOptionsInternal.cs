namespace Epic.OnlineServices.AntiCheatCommon;

internal struct RegisterEventOptionsInternal : ISettable<RegisterEventOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private uint m_EventId; //Field offset: 0x4
	private IntPtr m_EventName; //Field offset: 0x8
	private AntiCheatCommonEventType m_EventType; //Field offset: 0x10
	private uint m_ParamDefsCount; //Field offset: 0x14
	private IntPtr m_ParamDefs; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref RegisterEventOptions other) { }

}

