namespace Models.Models.CarPhysicsDragSettings;

public class CarPhysicsDragSettingsModel
{
	private readonly CarPhysicsDragDescription _physicsDragDescription; //Field offset: 0x10
	private readonly CarPhysicsDragSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float FullGroundedAngularDragZ
	{
		 get { } //Length: 203
	}

	public float NotFullGroundedAngularDrag
	{
		 get { } //Length: 203
	}

	public CarPhysicsDragSettingsModel(CarPhysicsDragDescription physicsDragDescription, CarPhysicsDragSettingsOverrideModel overrideModel) { }

	public float get_FullGroundedAngularDragZ() { }

	public float get_NotFullGroundedAngularDrag() { }

}

