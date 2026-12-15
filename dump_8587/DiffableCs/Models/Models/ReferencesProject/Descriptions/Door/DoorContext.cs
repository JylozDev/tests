namespace Models.ReferencesProject.Descriptions.Door;

public class DoorContext
{
	public Vector3 InteractPoint; //Field offset: 0x10
	public InteractDescription InteractDescription; //Field offset: 0x20
	public IReadOnlyList<SwingDoorPartDescription> SwingParts; //Field offset: 0x28
	public IReadOnlyList<SlideDoorPartDescription> SlideParts; //Field offset: 0x30
	public OBB LocalOBBForOpenedForwardState; //Field offset: 0x38
	public OBB LocalOBBForOpenedBackwardState; //Field offset: 0x84

	public DoorContext() { }

}

