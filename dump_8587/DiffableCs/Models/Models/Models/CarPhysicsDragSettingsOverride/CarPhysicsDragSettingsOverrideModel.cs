namespace Models.Models.CarPhysicsDragSettingsOverride;

public class CarPhysicsDragSettingsOverrideModel
{
	private readonly CarPhysicsDragSettingsOverrideData _data; //Field offset: 0x10

	public float FullGroundedAngularDragZ
	{
		 get { } //Length: 79
	}

	public float NotFullGroundedAngularDrag
	{
		 get { } //Length: 79
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 79
	}

	public CarPhysicsDragSettingsOverrideModel(CarPhysicsDragSettingsOverrideData data) { }

	public float get_FullGroundedAngularDragZ() { }

	public float get_NotFullGroundedAngularDrag() { }

	public bool get_OverrideEnabled() { }

	public void SetOverrideData(float notFullGroundedAngularDrag, float fullGroundedAngularDragZ) { }

}

