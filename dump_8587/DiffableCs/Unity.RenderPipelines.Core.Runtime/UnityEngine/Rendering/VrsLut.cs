namespace UnityEngine.Rendering;

[DefaultMember("Item")]
public class VrsLut
{
	private const uint Rate1x = 0; //Field offset: 0x0
	private const uint Rate2x = 1; //Field offset: 0x0
	private const uint Rate4x = 2; //Field offset: 0x0
	[SerializeField]
	private Color[] m_Data; //Field offset: 0x10

	public Color Item
	{
		 get { } //Length: 56
		 set { } //Length: 54
	}

	public VrsLut() { }

	public GraphicsBuffer CreateBuffer(bool forVisualization = false) { }

	public static VrsLut CreateDefault() { }

	private uint EncodeShadingRate(uint x, uint y) { }

	public Color get_Item(ShadingRateFragmentSize fragmentSize) { }

	private uint MapFragmentShadingRateToBinary(ShadingRateFragmentSize fs) { }

	public void set_Item(ShadingRateFragmentSize fragmentSize, Color value) { }

}

