namespace Models.Models.KinematicObjectsControllerStateModel;

public interface IKinematicObjectsControllerStateModel
{

	public long TransitionEndTs
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public KinematicObjectMovementStateDescription Value
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long get_TransitionEndTs() { }

	public KinematicObjectMovementStateDescription get_Value() { }

	public void set_TransitionEndTs(long value) { }

	public void set_Value(KinematicObjectMovementStateDescription value) { }

}

