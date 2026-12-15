namespace Models.Models.EntityGrid;

public class EntityGridModel
{
	[CompilerGenerated]
	private readonly ReplicationGridLayer <ReplicationGridLayer>k__BackingField; //Field offset: 0x10
	private int _x; //Field offset: 0x14
	private int _y; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsInGrid>k__BackingField; //Field offset: 0x1C

	public bool IsInGrid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ReplicationGridLayer ReplicationGridLayer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int X
	{
		 get { } //Length: 4
	}

	public int Y
	{
		 get { } //Length: 4
	}

	public EntityGridModel(ReplicationGridLayer description) { }

	[CompilerGenerated]
	public bool get_IsInGrid() { }

	[CompilerGenerated]
	public ReplicationGridLayer get_ReplicationGridLayer() { }

	public int get_X() { }

	public int get_Y() { }

	public bool IsEquals(int x, int y) { }

	public void Set(int x, int y) { }

	[CompilerGenerated]
	public void set_IsInGrid(bool value) { }

}

