namespace Epic.OnlineServices.Connect;

internal struct CreateUserOptionsInternal : ISettable<CreateUserOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_ContinuanceToken; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref CreateUserOptions other) { }

}

