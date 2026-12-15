namespace Epic.OnlineServices.TitleStorage;

internal struct QueryFileListOptionsInternal : ISettable<QueryFileListOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_ListOfTags; //Field offset: 0x10
	private uint m_ListOfTagsCount; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref QueryFileListOptions other) { }

}

