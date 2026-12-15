namespace Game.Battle.EntityModel.Plot;

public class PlotView : MonoBehaviour
{
	[SerializeField]
	public GameObject SpatialAudioParent; //Field offset: 0x20
	[SerializeField]
	public LocationPlotBuilderPanelView BuilderPanelView; //Field offset: 0x28

	public PlotView() { }

}

