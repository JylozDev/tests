namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/Texture3D.h")]
public sealed class Texture3D : Texture
{

	public int depth
	{
		[NativeName("GetTextureLayerCount")]
		 get { } //Length: 118
	}

	public TextureFormat format
	{
		[NativeName("GetTextureFormat")]
		 get { } //Length: 118
	}

	public virtual bool isReadable
	{
		 get { } //Length: 118
	}

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, IntPtr nativeTex) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount, IntPtr nativeTex) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount, IntPtr nativeTex, bool createUninitialized) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }

	public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool createUninitialized) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount) { }

	[ExcludeFromDocs]
	public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	[ExcludeFromDocs]
	public void Apply(bool updateMipmaps) { }

	[ExcludeFromDocs]
	public void Apply() { }

	[FreeFunction(Name = "Texture3DScripting::Apply", HasExplicitThis = True)]
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	private static void ApplyImpl_Injected(IntPtr _unity_self, bool updateMipmaps, bool makeNoLongerReadable) { }

	public void CopyPixels(Texture src) { }

	public void CopyPixels(Texture src, int srcElement, int srcMip, int dstElement, int dstMip) { }

	public void CopyPixels(Texture src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, int dstElement, int dstMip, int dstX, int dstY) { }

	[FreeFunction(Name = "Texture3DScripting::CopyPixels", HasExplicitThis = True, ThrowsException = True)]
	private void CopyPixels_Full(Texture src) { }

	private static void CopyPixels_Full_Injected(IntPtr _unity_self, IntPtr src) { }

	[FreeFunction(Name = "Texture3DScripting::CopyPixels", HasExplicitThis = True, ThrowsException = True)]
	private void CopyPixels_Region(Texture src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, int dstElement, int dstMip, int dstX, int dstY) { }

	private static void CopyPixels_Region_Injected(IntPtr _unity_self, IntPtr src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, int dstElement, int dstMip, int dstX, int dstY) { }

	[FreeFunction(Name = "Texture3DScripting::CopyPixels", HasExplicitThis = True, ThrowsException = True)]
	private void CopyPixels_Slice(Texture src, int srcElement, int srcMip, int dstElement, int dstMip) { }

	private static void CopyPixels_Slice_Injected(IntPtr _unity_self, IntPtr src, int srcElement, int srcMip, int dstElement, int dstMip) { }

	public static Texture3D CreateExternalTexture(int width, int height, int depth, TextureFormat format, bool mipChain, IntPtr nativeTex) { }

	[NativeName("GetTextureLayerCount")]
	public int get_depth() { }

	private static int get_depth_Injected(IntPtr _unity_self) { }

	[NativeName("GetTextureFormat")]
	public TextureFormat get_format() { }

	private static TextureFormat get_format_Injected(IntPtr _unity_self) { }

	public virtual bool get_isReadable() { }

	private static bool get_isReadable_Injected(IntPtr _unity_self) { }

	private IntPtr GetImageData() { }

	private static IntPtr GetImageData_Injected(IntPtr _unity_self) { }

	public Color GetPixel(int x, int y, int z, int mipLevel) { }

	[ExcludeFromDocs]
	public Color GetPixel(int x, int y, int z) { }

	public Color GetPixelBilinear(float u, float v, float w, int mipLevel) { }

	[ExcludeFromDocs]
	public Color GetPixelBilinear(float u, float v, float w) { }

	[NativeName("GetPixelBilinear")]
	private Color GetPixelBilinearImpl(int mip, float u, float v, float w) { }

	private static void GetPixelBilinearImpl_Injected(IntPtr _unity_self, int mip, float u, float v, float w, out Color ret) { }

	public NativeArray<T> GetPixelData(int mipLevel) { }

	[NativeName("GetPixel")]
	private Color GetPixelImpl(int mip, int x, int y, int z) { }

	private static void GetPixelImpl_Injected(IntPtr _unity_self, int mip, int x, int y, int z, out Color ret) { }

	[FreeFunction(Name = "Texture3DScripting::GetPixels", HasExplicitThis = True, ThrowsException = True)]
	public Color[] GetPixels(int miplevel) { }

	public Color[] GetPixels() { }

	private static Color[] GetPixels_Injected(IntPtr _unity_self, int miplevel) { }

	[FreeFunction(Name = "Texture3DScripting::GetPixels32", HasExplicitThis = True, ThrowsException = True)]
	public Color32[] GetPixels32(int miplevel) { }

	public Color32[] GetPixels32() { }

	private static Color32[] GetPixels32_Injected(IntPtr _unity_self, int miplevel) { }

	private static void Internal_Create(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	[FreeFunction("Texture3DScripting::Create")]
	private static bool Internal_CreateImpl(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags, IntPtr nativeTex) { }

	public void SetPixel(int x, int y, int z, Color color, int mipLevel) { }

	[ExcludeFromDocs]
	public void SetPixel(int x, int y, int z, Color color) { }

	public void SetPixelData(T[] data, int mipLevel, int sourceDataStartIndex = 0) { }

	public void SetPixelData(NativeArray<T> data, int mipLevel, int sourceDataStartIndex = 0) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixelData", HasExplicitThis = True, ThrowsException = True)]
	private bool SetPixelDataImpl(IntPtr data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex = 0) { }

	private static bool SetPixelDataImpl_Injected(IntPtr _unity_self, IntPtr data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixelDataArray", HasExplicitThis = True, ThrowsException = True)]
	private bool SetPixelDataImplArray(Array data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex = 0) { }

	private static bool SetPixelDataImplArray_Injected(IntPtr _unity_self, Array data, int mipLevel, int elementSize, int dataArraySize, int sourceDataStartIndex) { }

	[NativeName("SetPixel")]
	private void SetPixelImpl(int mip, int x, int y, int z, Color color) { }

	private static void SetPixelImpl_Injected(IntPtr _unity_self, int mip, int x, int y, int z, in Color color) { }

	public void SetPixels(Color[] colors) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixels", HasExplicitThis = True, ThrowsException = True)]
	public void SetPixels(Color[] colors, int miplevel) { }

	private static void SetPixels_Injected(IntPtr _unity_self, ref ManagedSpanWrapper colors, int miplevel) { }

	public void SetPixels32(Color32[] colors) { }

	[FreeFunction(Name = "Texture3DScripting::SetPixels32", HasExplicitThis = True, ThrowsException = True)]
	public void SetPixels32(Color32[] colors, int miplevel) { }

	private static void SetPixels32_Injected(IntPtr _unity_self, ref ManagedSpanWrapper colors, int miplevel) { }

	[FreeFunction("Texture3DScripting::UpdateExternalTexture", HasExplicitThis = True)]
	public void UpdateExternalTexture(IntPtr nativeTex) { }

	private static void UpdateExternalTexture_Injected(IntPtr _unity_self, IntPtr nativeTex) { }

	private static void ValidateIsNotCrunched(TextureCreationFlags flags) { }

}

