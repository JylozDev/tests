namespace Epic.OnlineServices.Ecom;

internal struct CheckoutEntryInternal : ISettable<CheckoutEntry>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_OfferId; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref CheckoutEntry other) { }

}

