namespace Models.Messages;

public class CheatSetHelicopterHandlingSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _helicopter; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _mainRotorCruiseAcceleration; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _mainRotorThrustMaxAcceleration; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _mainRotorThrustMaxDeceleration; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _maxPositiveVerticalVelocity; //Field offset: 0x40
	private readonly IPrimitiveData<Single> _maxNegativeVerticalVelocity; //Field offset: 0x48
	private readonly IPrimitiveData<Single> _maxHeightSoft; //Field offset: 0x50
	private readonly IPrimitiveData<Single> _maxHeightHard; //Field offset: 0x58
	private readonly IPrimitiveData<Single> _linearVelocityDamping; //Field offset: 0x60
	private readonly IPrimitiveData<Single> _rotationResistanceAroundX; //Field offset: 0x68
	private readonly IPrimitiveData<Single> _rotationResistanceAroundY; //Field offset: 0x70
	private readonly IPrimitiveData<Single> _rotationResistanceAroundZ; //Field offset: 0x78
	private readonly IPrimitiveData<Single> _tiltAccelerationAroundX; //Field offset: 0x80
	private readonly IPrimitiveData<Single> _tiltAccelerationAroundZ; //Field offset: 0x88
	private readonly IPrimitiveData<Single> _rotationAccelerationAroundY; //Field offset: 0x90
	private readonly IPrimitiveData<Single> _maxTiltAngleCos; //Field offset: 0x98
	private readonly IPrimitiveData<Single> _tiltAdditionalForceModifier; //Field offset: 0xA0
	private readonly IPrimitiveData<Single> _sideSlipForceModifier; //Field offset: 0xA8
	private readonly IPrimitiveData<Single> _sideSlipTorqueModifier; //Field offset: 0xB0

	public HelicopterDescription Helicopter
	{
		 get { } //Length: 70
	}

	public float LinearVelocityDamping
	{
		 get { } //Length: 70
	}

	public float MainRotorCruiseAcceleration
	{
		 get { } //Length: 70
	}

	public float MainRotorThrustMaxAcceleration
	{
		 get { } //Length: 70
	}

	public float MainRotorThrustMaxDeceleration
	{
		 get { } //Length: 70
	}

	public float MaxHeightHard
	{
		 get { } //Length: 70
	}

	public float MaxHeightSoft
	{
		 get { } //Length: 70
	}

	public float MaxNegativeVerticalVelocity
	{
		 get { } //Length: 70
	}

	public float MaxPositiveVerticalVelocity
	{
		 get { } //Length: 70
	}

	public float MaxTiltAngleCos
	{
		 get { } //Length: 73
	}

	public float RotationAccelerationAroundY
	{
		 get { } //Length: 73
	}

	public float RotationResistanceAroundX
	{
		 get { } //Length: 70
	}

	public float RotationResistanceAroundY
	{
		 get { } //Length: 70
	}

	public float RotationResistanceAroundZ
	{
		 get { } //Length: 70
	}

	public float SideSlipForceModifier
	{
		 get { } //Length: 73
	}

	public float SideSlipTorqueModifier
	{
		 get { } //Length: 73
	}

	public float TiltAccelerationAroundX
	{
		 get { } //Length: 73
	}

	public float TiltAccelerationAroundZ
	{
		 get { } //Length: 73
	}

	public float TiltAdditionalForceModifier
	{
		 get { } //Length: 73
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetHelicopterHandlingSettingsOverrideMessage(HelicopterDescription helicopter, float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float maxHeightSoft, float maxHeightHard, float linearVelocityDamping, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float maxTiltAngleCos, float tiltAdditionalForceModifier, float sideSlipForceModifier, float sideSlipTorqueModifier) { }

	public CheatSetHelicopterHandlingSettingsOverrideMessage() { }

	public HelicopterDescription get_Helicopter() { }

	public float get_LinearVelocityDamping() { }

	public float get_MainRotorCruiseAcceleration() { }

	public float get_MainRotorThrustMaxAcceleration() { }

	public float get_MainRotorThrustMaxDeceleration() { }

	public float get_MaxHeightHard() { }

	public float get_MaxHeightSoft() { }

	public float get_MaxNegativeVerticalVelocity() { }

	public float get_MaxPositiveVerticalVelocity() { }

	public float get_MaxTiltAngleCos() { }

	public float get_RotationAccelerationAroundY() { }

	public float get_RotationResistanceAroundX() { }

	public float get_RotationResistanceAroundY() { }

	public float get_RotationResistanceAroundZ() { }

	public float get_SideSlipForceModifier() { }

	public float get_SideSlipTorqueModifier() { }

	public float get_TiltAccelerationAroundX() { }

	public float get_TiltAccelerationAroundZ() { }

	public float get_TiltAdditionalForceModifier() { }

	public virtual string get_Type() { }

}

