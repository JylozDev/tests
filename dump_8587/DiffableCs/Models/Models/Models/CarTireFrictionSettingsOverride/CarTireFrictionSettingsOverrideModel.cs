namespace Models.Models.CarTireFrictionSettingsOverride;

public class CarTireFrictionSettingsOverrideModel
{
	private readonly CarTireFrictionSettingsOverrideData _data; //Field offset: 0x10
	private int _dataVersion; //Field offset: 0x18
	private Curve _fwLongFrictionCurve; //Field offset: 0x20
	private Curve _fwLatFrictionCurve; //Field offset: 0x28
	private Curve _bwLongFrictionCurve; //Field offset: 0x30
	private Curve _bwLatFrictionCurve; //Field offset: 0x38

	public float BWBlockFrictionStiffness
	{
		 get { } //Length: 79
	}

	public float BWFrictionStiffness
	{
		 get { } //Length: 79
	}

	public Curve BWLatFrictionCurve
	{
		 get { } //Length: 26
	}

	public Curve BWLongFrictionCurve
	{
		 get { } //Length: 26
	}

	public float FrictionForceApplyOffsetYAlongLinkDirection
	{
		 get { } //Length: 79
	}

	public float FWBlockFrictionStiffness
	{
		 get { } //Length: 79
	}

	public float FWFrictionStiffness
	{
		 get { } //Length: 79
	}

	public Curve FWLatFrictionCurve
	{
		 get { } //Length: 26
	}

	public Curve FWLongFrictionCurve
	{
		 get { } //Length: 26
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 85
	}

	public CarTireFrictionSettingsOverrideModel(CarTireFrictionSettingsOverrideData data) { }

	private void AlignLocalVersionWithDataVersion() { }

	public float get_BWBlockFrictionStiffness() { }

	public float get_BWFrictionStiffness() { }

	public Curve get_BWLatFrictionCurve() { }

	public Curve get_BWLongFrictionCurve() { }

	public float get_FrictionForceApplyOffsetYAlongLinkDirection() { }

	public float get_FWBlockFrictionStiffness() { }

	public float get_FWFrictionStiffness() { }

	public Curve get_FWLatFrictionCurve() { }

	public Curve get_FWLongFrictionCurve() { }

	public bool get_OverrideEnabled() { }

	public void SetOverrideData(Byte[] fwLongFrictionCurve, Byte[] fwLatFrictionCurve, float fwFrictionStiffness, float fwBlockFrictionStiffness, Byte[] bwLongFrictionCurve, Byte[] bwLatFrictionCurve, float bwFrictionStiffness, float bwBlockFrictionStiffness, float frictionForceApplyOffsetYAlongLinkDirection) { }

}

