namespace Epic.OnlineServices.Ecom;

internal struct CopyItemImageInfoByIndexOptionsInternal : ISettable<CopyItemImageInfoByIndexOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_ItemId; //Field offset: 0x10
	private uint m_ImageInfoIndex; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref CopyItemImageInfoByIndexOptions other) { }

}

