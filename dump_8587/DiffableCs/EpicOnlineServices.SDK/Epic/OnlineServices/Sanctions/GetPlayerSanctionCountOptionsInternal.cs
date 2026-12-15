namespace Epic.OnlineServices.Sanctions;

internal struct GetPlayerSanctionCountOptionsInternal : ISettable<GetPlayerSanctionCountOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_TargetUserId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref GetPlayerSanctionCountOptions other) { }

}

