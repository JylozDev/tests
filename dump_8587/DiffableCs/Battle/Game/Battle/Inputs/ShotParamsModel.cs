namespace Game.Battle.Inputs;

public class ShotParamsModel
{
	[CompilerGenerated]
	private bool <IsSet>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <PlayerTs>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Vector3 <LookDirection>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsFirstInQueue>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <IsFollowingPrevious>k__BackingField; //Field offset: 0x2D

	public private bool IsFirstInQueue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsFollowingPrevious
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsSet
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector3 LookDirection
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private long PlayerTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public ShotParamsModel() { }

	[CompilerGenerated]
	public bool get_IsFirstInQueue() { }

	[CompilerGenerated]
	public bool get_IsFollowingPrevious() { }

	[CompilerGenerated]
	public bool get_IsSet() { }

	[CompilerGenerated]
	public Vector3 get_LookDirection() { }

	[CompilerGenerated]
	public long get_PlayerTs() { }

	public void Set(long playerTs, Vector3 lookDirection, bool isFirstInQueue, bool isFollowingPreviousShot) { }

	[CompilerGenerated]
	private void set_IsFirstInQueue(bool value) { }

	[CompilerGenerated]
	private void set_IsFollowingPrevious(bool value) { }

	[CompilerGenerated]
	private void set_IsSet(bool value) { }

	[CompilerGenerated]
	private void set_LookDirection(Vector3 value) { }

	[CompilerGenerated]
	private void set_PlayerTs(long value) { }

	public void Unset() { }

}

