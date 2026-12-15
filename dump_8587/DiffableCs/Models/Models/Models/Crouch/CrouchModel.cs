namespace Models.Models.Crouch;

public class CrouchModel
{
	private readonly IPrimitiveData<Boolean> _isCrouching; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _transitionEndTs; //Field offset: 0x18
	private readonly long _transitionTime; //Field offset: 0x20

	public bool IsCrouching
	{
		 get { } //Length: 70
	}

	public bool IsInTransition
	{
		 get { } //Length: 127
	}

	public long TransitionEndTs
	{
		 get { } //Length: 70
	}

	public CrouchModel(IPrimitiveData<Boolean> isCrouching, IPrimitiveData<Int64> transitionEndTs, long transitionTime) { }

	public bool get_IsCrouching() { }

	public bool get_IsInTransition() { }

	public long get_TransitionEndTs() { }

	public float GetValue(long now) { }

	public void ResetOnRespawn() { }

	public void SetCrouch(long now, bool value) { }

	public void StopTransition() { }

}

