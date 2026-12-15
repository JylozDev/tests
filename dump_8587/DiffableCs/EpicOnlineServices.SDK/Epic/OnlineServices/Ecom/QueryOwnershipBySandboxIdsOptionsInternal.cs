namespace Epic.OnlineServices.Ecom;

internal struct QueryOwnershipBySandboxIdsOptionsInternal : ISettable<QueryOwnershipBySandboxIdsOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_SandboxIds; //Field offset: 0x10
	private uint m_SandboxIdsCount; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref QueryOwnershipBySandboxIdsOptions other) { }

}

