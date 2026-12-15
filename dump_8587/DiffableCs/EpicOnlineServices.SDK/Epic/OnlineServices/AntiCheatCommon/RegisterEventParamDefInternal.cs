namespace Epic.OnlineServices.AntiCheatCommon;

internal struct RegisterEventParamDefInternal : ISettable<RegisterEventParamDef>, IDisposable
{
	private IntPtr m_ParamName; //Field offset: 0x0
	private AntiCheatCommonEventParamType m_ParamType; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref RegisterEventParamDef other) { }

}

