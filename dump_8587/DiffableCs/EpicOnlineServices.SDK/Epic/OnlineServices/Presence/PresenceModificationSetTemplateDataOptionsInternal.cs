namespace Epic.OnlineServices.Presence;

internal struct PresenceModificationSetTemplateDataOptionsInternal : ISettable<PresenceModificationSetTemplateDataOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Key; //Field offset: 0x8
	private PresenceModificationSetTemplateDataOptionsValueInternal m_Value; //Field offset: 0x10
	private PresenceModificationTemplateType m_ValueType; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref PresenceModificationSetTemplateDataOptions other) { }

}

