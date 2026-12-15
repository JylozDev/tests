namespace Models.ReferencesProject.Descriptions.Plot;

public class PlotContainerContext
{
	public Vector3 InteractPoint; //Field offset: 0x10
	public InteractDescription InteractDescription; //Field offset: 0x20
	public CollidersDescription Colliders; //Field offset: 0x28

	public PlotContainerContext() { }

}

