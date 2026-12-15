namespace Epic.OnlineServices.AntiCheatCommon;

internal struct LogEventParamPairInternal : ISettable<LogEventParamPair>, IDisposable
{
	private AntiCheatCommonEventParamType m_ParamValueType; //Field offset: 0x0
	private LogEventParamPairParamValueInternal m_ParamValue; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref LogEventParamPair other) { }

}

