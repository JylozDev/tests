namespace Tripolygon.UModelerX.Runtime;

public class HotspotLayoutCreateCommand : HotspotCommand
{
	[SerializeField]
	private HotspotLayout hotspotLayoutData; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <Pos0>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <Pos1>k__BackingField; //Field offset: 0x50

	public int NewHostpotLayoutIndex
	{
		 get { } //Length: 21
	}

	public internal Vector2 Pos0
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public internal Vector2 Pos1
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public HotspotLayoutCreateCommand() { }

	public int get_NewHostpotLayoutIndex() { }

	[CompilerGenerated]
	public Vector2 get_Pos0() { }

	[CompilerGenerated]
	public Vector2 get_Pos1() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	internal void set_Pos0(Vector2 value) { }

	[CompilerGenerated]
	internal void set_Pos1(Vector2 value) { }

	public void UpdatePos() { }

}

