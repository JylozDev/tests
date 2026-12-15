namespace UnityEngine;

[NativeHeader("Runtime/Graphics/LightmapData.h")]
[UsedByNativeCode]
public sealed class LightmapData
{
	internal Texture2D m_Light; //Field offset: 0x10
	internal Texture2D m_Dir; //Field offset: 0x18
	internal Texture2D m_ShadowMask; //Field offset: 0x20

	public Texture2D lightmapColor
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public Texture2D lightmapDir
	{
		 set { } //Length: 13
	}

	public Texture2D shadowMask
	{
		 set { } //Length: 13
	}

	public LightmapData() { }

	public Texture2D get_lightmapColor() { }

	public void set_lightmapColor(Texture2D value) { }

	public void set_lightmapDir(Texture2D value) { }

	public void set_shadowMask(Texture2D value) { }

}

