namespace Models.Messages;

public class CheatSetCarTireFrictionSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x20
	private readonly IPrimitiveData<Byte[]> _fwLongFrictionCurve; //Field offset: 0x28
	private readonly IPrimitiveData<Byte[]> _fwLatFrictionCurve; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _fwFrictionStiffness; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _fwBlockFrictionStiffness; //Field offset: 0x40
	private readonly IPrimitiveData<Byte[]> _bwLongFrictionCurve; //Field offset: 0x48
	private readonly IPrimitiveData<Byte[]> _bwLatFrictionCurve; //Field offset: 0x50
	private readonly IPrimitiveData<Single> _bwFrictionStiffness; //Field offset: 0x58
	private readonly IPrimitiveData<Single> _bwBlockFrictionStiffness; //Field offset: 0x60
	private readonly IPrimitiveData<Single> _frictionForceApplyOffsetYAlongLinkDirection; //Field offset: 0x68

	public float BWBlockFrictionStiffness
	{
		 get { } //Length: 70
	}

	public float BWFrictionStiffness
	{
		 get { } //Length: 70
	}

	public Byte[] BWLatFrictionCurve
	{
		 get { } //Length: 70
	}

	public Byte[] BWLongFrictionCurve
	{
		 get { } //Length: 70
	}

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public float FrictionForceApplyOffsetYAlongLinkDirection
	{
		 get { } //Length: 70
	}

	public float FWBlockFrictionStiffness
	{
		 get { } //Length: 70
	}

	public float FWFrictionStiffness
	{
		 get { } //Length: 70
	}

	public Byte[] FWLatFrictionCurve
	{
		 get { } //Length: 70
	}

	public Byte[] FWLongFrictionCurve
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetCarTireFrictionSettingsOverrideMessage(CarDescription car, Byte[] fwLongFrictionCurve, Byte[] fwLatFrictionCurve, float fwFrictionStiffness, float fwBlockFrictionStiffness, Byte[] bwLongFrictionCurve, Byte[] bwLatFrictionCurve, float bwFrictionStiffness, float bwBlockFrictionStiffness, float frictionForceApplyOffsetYAlongLinkDirection) { }

	public CheatSetCarTireFrictionSettingsOverrideMessage() { }

	public float get_BWBlockFrictionStiffness() { }

	public float get_BWFrictionStiffness() { }

	public Byte[] get_BWLatFrictionCurve() { }

	public Byte[] get_BWLongFrictionCurve() { }

	public CarDescription get_Car() { }

	public float get_FrictionForceApplyOffsetYAlongLinkDirection() { }

	public float get_FWBlockFrictionStiffness() { }

	public float get_FWFrictionStiffness() { }

	public Byte[] get_FWLatFrictionCurve() { }

	public Byte[] get_FWLongFrictionCurve() { }

	public virtual string get_Type() { }

}

