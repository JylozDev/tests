namespace Models.Models.SafeDoor;

public class SafeDoorModel
{
	private readonly IPrimitiveData<Boolean> _isUnlocked; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _unlockEndTs; //Field offset: 0x18
	private readonly IPrimitiveData<Boolean> _isWaitingForTransition; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SafeDoorDescription <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <ShouldSwitchState>k__BackingField; //Field offset: 0x30

	public SafeDoorDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsUnlocked
	{
		 get { } //Length: 70
	}

	public bool IsUnlockInProcess
	{
		 get { } //Length: 127
	}

	public bool IsWaitingForTransition
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public bool ShouldSwitchState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long UnlockEndTs
	{
		 get { } //Length: 70
	}

	public SafeDoorModel(SafeDoorData data, SafeDoorDescription description) { }

	public void FinishUnlock() { }

	[CompilerGenerated]
	public SafeDoorDescription get_Description() { }

	public bool get_IsUnlocked() { }

	public bool get_IsUnlockInProcess() { }

	public bool get_IsWaitingForTransition() { }

	[CompilerGenerated]
	public bool get_ShouldSwitchState() { }

	public long get_UnlockEndTs() { }

	public void Lock() { }

	public void Reset() { }

	public void set_IsWaitingForTransition(bool value) { }

	[CompilerGenerated]
	public void set_ShouldSwitchState(bool value) { }

	public void StartUnlock(long now) { }

	public void StopUnlock() { }

}

