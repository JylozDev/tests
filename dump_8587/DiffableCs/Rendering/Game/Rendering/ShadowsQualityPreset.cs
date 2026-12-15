namespace Game.Rendering;

public class ShadowsQualityPreset
{
	public bool CastShadows; //Field offset: 0x10
	public ShadowResolutionExtended ShadowsResolution; //Field offset: 0x14
	public float ShadowDistance; //Field offset: 0x18
	[Range(1, 4)]
	public int ShadowCascadeCount; //Field offset: 0x1C
	[Range(0, 100)]
	[SerializeField]
	private float _shadowCascadeSplit1; //Field offset: 0x20
	[Range(0, 100)]
	[SerializeField]
	private float _shadowCascadeSplit2; //Field offset: 0x24
	[Range(0, 100)]
	[SerializeField]
	private float _shadowCascadeSplit3; //Field offset: 0x28
	[Range(0, 100)]
	[SerializeField]
	private float _shadowCascadeLastBorder; //Field offset: 0x2C

	public float ShadowCascadeLastBorder
	{
		 get { } //Length: 14
		 set { } //Length: 14
	}

	public float ShadowCascadeSplit1
	{
		 get { } //Length: 14
		 set { } //Length: 14
	}

	public float ShadowCascadeSplit2
	{
		 get { } //Length: 14
		 set { } //Length: 14
	}

	public float ShadowCascadeSplit3
	{
		 get { } //Length: 14
		 set { } //Length: 14
	}

	public ShadowsQualityPreset() { }

	public float get_ShadowCascadeLastBorder() { }

	public float get_ShadowCascadeSplit1() { }

	public float get_ShadowCascadeSplit2() { }

	public float get_ShadowCascadeSplit3() { }

	public void set_ShadowCascadeLastBorder(float value) { }

	public void set_ShadowCascadeSplit1(float value) { }

	public void set_ShadowCascadeSplit2(float value) { }

	public void set_ShadowCascadeSplit3(float value) { }

}

