namespace Game.Battle.Entities.Plot.Builder;

public class PlotCompoundWallView : MonoBehaviour
{
	[SerializeField]
	public DoorEntityView[] Doors; //Field offset: 0x20
	[SerializeField]
	public KinematicObjectsControllerView[] KinematicObjectsControllers; //Field offset: 0x28
	[SerializeField]
	public CinemachineVirtualCamera PresentationCamera; //Field offset: 0x30
	[SerializeField]
	public PlotDefenseBlockView DefenseBlockView; //Field offset: 0x38
	[SerializeField]
	public List<OrientedBoundingBoxData> GrassObbs; //Field offset: 0x40

	public PlotCompoundWallView() { }

}

