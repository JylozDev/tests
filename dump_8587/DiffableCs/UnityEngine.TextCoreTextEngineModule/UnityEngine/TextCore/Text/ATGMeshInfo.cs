namespace UnityEngine.TextCore.Text;

[NativeHeader("Modules/TextCoreTextEngine/Native/ATGMeshInfo.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct ATGMeshInfo
{
	private IntPtr m_TextElementInfosPtr; //Field offset: 0x0
	private int m_TextElementCount; //Field offset: 0x8
	public int textAssetId; //Field offset: 0xC

	public Span<NativeTextElementInfo> textElementInfos
	{
		 get { } //Length: 128
	}

	public Span<NativeTextElementInfo> get_textElementInfos() { }

}

