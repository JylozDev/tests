namespace Models.References.Car;

[BinarySerializable]
public class CarPhysicsDragDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <NotFullGroundedAngularDrag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <FullGroundedAngularDragZ>k__BackingField; //Field offset: 0x24

	public float FullGroundedAngularDragZ
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float NotFullGroundedAngularDrag
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarPhysicsDragDescription(string id, int index, float notFullGroundedAngularDrag, float fullGroundedAngularDragZ) { }

	[CompilerGenerated]
	public float get_FullGroundedAngularDragZ() { }

	[CompilerGenerated]
	public float get_NotFullGroundedAngularDrag() { }

}

