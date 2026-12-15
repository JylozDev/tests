namespace Game.Battle.Inputs;

public class ShotInputLockModel
{
	[CompilerGenerated]
	private bool <IsShotInputTriggered>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsLockedBySprint>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private bool <IsLockedByReloading>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private bool <IsLockedByAimTransition>k__BackingField; //Field offset: 0x13

	public bool IsLockActive
	{
		 get { } //Length: 20
	}

	public private bool IsLockedByAimTransition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsLockedByReloading
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsLockedBySprint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsShotInputTriggered
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ShotInputLockModel() { }

	public void AimTransitionLock() { }

	public void AimTransitionUnlock() { }

	public bool get_IsLockActive() { }

	[CompilerGenerated]
	public bool get_IsLockedByAimTransition() { }

	[CompilerGenerated]
	public bool get_IsLockedByReloading() { }

	[CompilerGenerated]
	public bool get_IsLockedBySprint() { }

	[CompilerGenerated]
	public bool get_IsShotInputTriggered() { }

	public void ReloadingLock() { }

	public void ReloadingUnlock() { }

	[CompilerGenerated]
	private void set_IsLockedByAimTransition(bool value) { }

	[CompilerGenerated]
	private void set_IsLockedByReloading(bool value) { }

	[CompilerGenerated]
	private void set_IsLockedBySprint(bool value) { }

	[CompilerGenerated]
	public void set_IsShotInputTriggered(bool value) { }

	public void SprintLock() { }

	public void SprintUnlock() { }

}

