namespace Epic.OnlineServices.Ecom;

internal struct SandboxIdItemOwnershipInternal : IGettable<SandboxIdItemOwnership>
{
	private IntPtr m_SandboxId; //Field offset: 0x0
	private IntPtr m_OwnedCatalogItemIds; //Field offset: 0x8
	private uint m_OwnedCatalogItemIdsCount; //Field offset: 0x10

	public override void Get(out SandboxIdItemOwnership other) { }

}

