namespace Models.Data.SettingsOverride.Cars;

public class CarPhysicsDragSettingsOverrideData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <OverrideEnabled>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <NotFullGroundedAngularDrag>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <FullGroundedAngularDragZ>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Single> FullGroundedAngularDragZ
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> NotFullGroundedAngularDrag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> OverrideEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarPhysicsDragSettingsOverrideData() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_FullGroundedAngularDragZ() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_NotFullGroundedAngularDrag() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_OverrideEnabled() { }

}

