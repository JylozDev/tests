namespace Epic.OnlineServices.AntiCheatClient;

internal struct GetSystemRequirementStatusOptionsInternal : ISettable<GetSystemRequirementStatusOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private AntiCheatCommonClientSystemConfig m_ClientSystemConfig; //Field offset: 0x4
	private uint m_OutReasonLength; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref GetSystemRequirementStatusOptions other) { }

}

