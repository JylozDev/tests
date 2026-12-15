namespace UnityEngine.Rendering.Universal;

internal class LightBuffer
{
	internal static readonly int kMax; //Field offset: 0x0
	internal static readonly int kCount; //Field offset: 0x4
	internal static readonly int kLightMod; //Field offset: 0x8
	internal static readonly int kBatchMax; //Field offset: 0xC
	private GraphicsBuffer m_GraphicsBuffer; //Field offset: 0x10
	private NativeArray<Int32> m_Markers; //Field offset: 0x18
	private NativeArray<PerLight2D> m_NativeBuffer; //Field offset: 0x28

	internal GraphicsBuffer graphicsBuffer
	{
		internal get { } //Length: 200
	}

	internal NativeArray<Int32> lightMarkers
	{
		internal get { } //Length: 11
	}

	internal NativeArray<PerLight2D> nativeBuffer
	{
		internal get { } //Length: 11
	}

	private static LightBuffer() { }

	public LightBuffer() { }

	internal GraphicsBuffer get_graphicsBuffer() { }

	internal NativeArray<Int32> get_lightMarkers() { }

	internal NativeArray<PerLight2D> get_nativeBuffer() { }

	internal void Release() { }

	internal void Reset() { }

}

