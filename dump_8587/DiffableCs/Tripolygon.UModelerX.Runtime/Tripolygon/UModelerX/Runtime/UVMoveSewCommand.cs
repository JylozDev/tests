namespace Tripolygon.UModelerX.Runtime;

public class UVMoveSewCommand : UVEditorCompositeCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <MoveLoopIDs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <TargetLoopIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private int <UVChannel>k__BackingField; //Field offset: 0x70

	public Int32[] MoveLoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Int32[] TargetLoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int UVChannel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public UVMoveSewCommand() { }

	public UVMoveSewCommand(IEnumerable<Int32> inMoveLoop, IEnumerable<Int32> inTargetLoop, int uvChannel) { }

	protected virtual void ExecuteCommandsImpl() { }

	[CompilerGenerated]
	public Int32[] get_MoveLoopIDs() { }

	[CompilerGenerated]
	public Int32[] get_TargetLoopIDs() { }

	[CompilerGenerated]
	public int get_UVChannel() { }

	public static ValueTuple<Vector2, Vector2, Single, Vector2> GetMatchingVector(Vector2 vectorMove0, Vector2 vectorMove1, Vector2 vectorTarget0, Vector2 vectorTarget1) { }

	private bool IsCheckValidLoops() { }

	[CompilerGenerated]
	public void set_MoveLoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_TargetLoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_UVChannel(int value) { }

}

