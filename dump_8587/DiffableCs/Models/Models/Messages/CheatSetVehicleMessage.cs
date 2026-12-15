namespace Models.Messages;

public class CheatSetVehicleMessage : Message
{
	private readonly IPrimitiveData<Boolean> _setPositionAndOrientation; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _positionX; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _positionY; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _positionZ; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _rotationEulerX; //Field offset: 0x40
	private readonly IPrimitiveData<Single> _rotationEulerY; //Field offset: 0x48
	private readonly IPrimitiveData<Single> _rotationEulerZ; //Field offset: 0x50
	private readonly IPrimitiveData<Boolean> _useLocalVelocities; //Field offset: 0x58
	private readonly IPrimitiveData<Boolean> _setLinearVelocity; //Field offset: 0x60
	private readonly IPrimitiveData<Single> _linearVelocityX; //Field offset: 0x68
	private readonly IPrimitiveData<Single> _linearVelocityY; //Field offset: 0x70
	private readonly IPrimitiveData<Single> _linearVelocityZ; //Field offset: 0x78
	private readonly IPrimitiveData<Boolean> _setAngularVelocity; //Field offset: 0x80
	private readonly IPrimitiveData<Single> _angularVelocityX; //Field offset: 0x88
	private readonly IPrimitiveData<Single> _angularVelocityY; //Field offset: 0x90
	private readonly IPrimitiveData<Single> _angularVelocityZ; //Field offset: 0x98
	private readonly IPrimitiveData<Boolean> _setForce; //Field offset: 0xA0
	private readonly IPrimitiveData<Single> _forceLocalArmX; //Field offset: 0xA8
	private readonly IPrimitiveData<Single> _forceLocalArmY; //Field offset: 0xB0
	private readonly IPrimitiveData<Single> _forceLocalArmZ; //Field offset: 0xB8
	private readonly IPrimitiveData<Single> _forceLocalX; //Field offset: 0xC0
	private readonly IPrimitiveData<Single> _forceLocalY; //Field offset: 0xC8
	private readonly IPrimitiveData<Single> _forceLocalZ; //Field offset: 0xD0

	public Vector3 AngularVelocity
	{
		 get { } //Length: 197
	}

	public Vector3 EulerRotation
	{
		 get { } //Length: 188
	}

	public Vector3 ForceLocal
	{
		 get { } //Length: 197
	}

	public Vector3 ForceLocalArm
	{
		 get { } //Length: 197
	}

	public Vector3 LinearVelocity
	{
		 get { } //Length: 188
	}

	public Vector3 Position
	{
		 get { } //Length: 188
	}

	public bool SetAngularVelocity
	{
		 get { } //Length: 73
	}

	public bool SetForce
	{
		 get { } //Length: 73
	}

	public bool SetLinearVelocity
	{
		 get { } //Length: 70
	}

	public bool SetPositionAndOrientation
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public bool UseLocalVelocities
	{
		 get { } //Length: 70
	}

	public CheatSetVehicleMessage(bool setPositionAndOrientation, float positionX, float positionY, float positionZ, float rotationEulerX, float rotationEulerY, float rotationEulerZ, bool useLocalVelocities, bool setLinearVelocity, float linearVelocityX, float linearVelocityY, float linearVelocityZ, bool setAngularVelocity, float angularVelocityX, float angularVelocityY, float angularVelocityZ, bool setForce, float forceLocalArmX, float forceLocalArmY, float forceLocalArmZ, float forceLocalX, float forceLocalY, float forceLocalZ) { }

	public CheatSetVehicleMessage() { }

	public Vector3 get_AngularVelocity() { }

	public Vector3 get_EulerRotation() { }

	public Vector3 get_ForceLocal() { }

	public Vector3 get_ForceLocalArm() { }

	public Vector3 get_LinearVelocity() { }

	public Vector3 get_Position() { }

	public bool get_SetAngularVelocity() { }

	public bool get_SetForce() { }

	public bool get_SetLinearVelocity() { }

	public bool get_SetPositionAndOrientation() { }

	public virtual string get_Type() { }

	public bool get_UseLocalVelocities() { }

}

