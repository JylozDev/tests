namespace Game.Locations;

public class LocationWiresView
{
	[SerializeField]
	public Material Material; //Field offset: 0x10
	[SerializeField]
	public WireAnimationSettings Settings; //Field offset: 0x18
	[SerializeField]
	public List<MeshRenderer> Wires; //Field offset: 0x20

	public LocationWiresView() { }

}

