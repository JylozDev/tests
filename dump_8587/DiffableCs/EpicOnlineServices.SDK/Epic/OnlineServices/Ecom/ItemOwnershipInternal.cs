namespace Epic.OnlineServices.Ecom;

internal struct ItemOwnershipInternal : IGettable<ItemOwnership>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Id; //Field offset: 0x8
	private OwnershipStatus m_OwnershipStatus; //Field offset: 0x10

	public override void Get(out ItemOwnership other) { }

}

