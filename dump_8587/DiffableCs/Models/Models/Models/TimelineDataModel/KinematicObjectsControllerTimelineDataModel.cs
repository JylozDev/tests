namespace Models.Models.TimelineDataModel;

public class KinematicObjectsControllerTimelineDataModel : ITimelineDataModel<KinematicObjectsControllerTimelineData>
{
	private readonly IKinematicObjectsControllerStateModel _state; //Field offset: 0x10

	public KinematicObjectsControllerTimelineDataModel(IKinematicObjectsControllerStateModel state) { }

	public override KinematicObjectsControllerTimelineData Build() { }

}

