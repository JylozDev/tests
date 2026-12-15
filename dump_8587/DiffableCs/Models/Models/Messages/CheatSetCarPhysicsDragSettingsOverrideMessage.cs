namespace Models.Messages;

public class CheatSetCarPhysicsDragSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _notFullGroundedAngularDrag; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _fullGroundedAngularDragZ; //Field offset: 0x30

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public float FullGroundedAngularDragZ
	{
		 get { } //Length: 70
	}

	public float NotFullGroundedAngularDrag
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetCarPhysicsDragSettingsOverrideMessage(CarDescription car, float notFullGroundedAngularDrag, float fullGroundedAngularDragZ) { }

	public CheatSetCarPhysicsDragSettingsOverrideMessage() { }

	public CarDescription get_Car() { }

	public float get_FullGroundedAngularDragZ() { }

	public float get_NotFullGroundedAngularDrag() { }

	public virtual string get_Type() { }

}

