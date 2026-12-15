namespace Models.Models.KinematicObjectsControllerStateModel;

public class KinematicObjectsControllerStateModel : IKinematicObjectsControllerStateModel
{
	private readonly IPrimitiveData<KinematicObjectMovementStateDescription> _state; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _stateChangeOverTs; //Field offset: 0x18

	public override long TransitionEndTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public override KinematicObjectMovementStateDescription Value
	{
		 get { } //Length: 181
		 set { } //Length: 73
	}

	public KinematicObjectsControllerStateModel(IPrimitiveData<KinematicObjectMovementStateDescription> state, IPrimitiveData<Int64> stateChangeOverTs) { }

	public override long get_TransitionEndTs() { }

	public override KinematicObjectMovementStateDescription get_Value() { }

	public override void set_TransitionEndTs(long value) { }

	public override void set_Value(KinematicObjectMovementStateDescription value) { }

}

