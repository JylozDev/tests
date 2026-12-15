namespace Models.Models.CarTireFrictionSettings;

public class CarTireFrictionSettingsModel
{
	private readonly CarTireFrictionDescription _tireFrictionDescription; //Field offset: 0x10
	private readonly CarTireFrictionSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float BWBlockFrictionStiffness
	{
		 get { } //Length: 203
	}

	public float BWFrictionStiffness
	{
		 get { } //Length: 203
	}

	public Curve BWLatFrictionCurve
	{
		 get { } //Length: 149
	}

	public Curve BWLongFrictionCurve
	{
		 get { } //Length: 149
	}

	public float FrictionForceApplyOffsetYAlongLinkDirection
	{
		 get { } //Length: 203
	}

	public float FWBlockFrictionStiffness
	{
		 get { } //Length: 203
	}

	public float FWFrictionStiffness
	{
		 get { } //Length: 203
	}

	public Curve FWLatFrictionCurve
	{
		 get { } //Length: 149
	}

	public Curve FWLongFrictionCurve
	{
		 get { } //Length: 149
	}

	public float MaxSlipRatio
	{
		 get { } //Length: 28
	}

	public float SlipRatioSlippingThreshold
	{
		 get { } //Length: 28
	}

	public CarTireFrictionSettingsModel(CarTireFrictionDescription tireFrictionDescription, CarTireFrictionSettingsOverrideModel overrideModel) { }

	public float get_BWBlockFrictionStiffness() { }

	public float get_BWFrictionStiffness() { }

	public Curve get_BWLatFrictionCurve() { }

	public Curve get_BWLongFrictionCurve() { }

	public float get_FrictionForceApplyOffsetYAlongLinkDirection() { }

	public float get_FWBlockFrictionStiffness() { }

	public float get_FWFrictionStiffness() { }

	public Curve get_FWLatFrictionCurve() { }

	public Curve get_FWLongFrictionCurve() { }

	public float get_MaxSlipRatio() { }

	public float get_SlipRatioSlippingThreshold() { }

}

