namespace Models.Models.TimelineDataModel;

public class GrenadeTimelineDataModel : ITimelineDataModel<GrenadeTimelineData>
{
	private readonly GrenadeTransformModel _transform; //Field offset: 0x10
	private readonly VelocityModel _sourceVelocity; //Field offset: 0x18
	private readonly IPrimitiveModel<Int64> _sourceTs; //Field offset: 0x20
	private readonly GrenadeFlyPhysicsModel _flyPhysics; //Field offset: 0x28

	public GrenadeTimelineDataModel(GrenadeTransformModel transform, VelocityModel sourceVelocity, IPrimitiveModel<Int64> sourceTs, GrenadeFlyPhysicsModel flyPhysics) { }

	public override GrenadeTimelineData Build() { }

}

