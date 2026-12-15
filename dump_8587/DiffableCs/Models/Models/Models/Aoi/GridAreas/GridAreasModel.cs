namespace Models.Models.Aoi.GridAreas;

public class GridAreasModel
{
	[CompilerGenerated]
	private readonly ReplicationGridLayer <ReplicationGridLayer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly GridCellsArea <Enter>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly GridCellsArea <Leave>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsChanged>k__BackingField; //Field offset: 0x28

	public GridCellsArea Enter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public GridCellsArea Leave
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReplicationGridLayer ReplicationGridLayer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GridAreasModel(ReplicationGridLayer replicationGridLayer) { }

	[CompilerGenerated]
	public GridCellsArea get_Enter() { }

	[CompilerGenerated]
	public bool get_IsChanged() { }

	[CompilerGenerated]
	public GridCellsArea get_Leave() { }

	[CompilerGenerated]
	public ReplicationGridLayer get_ReplicationGridLayer() { }

	[CompilerGenerated]
	public void set_IsChanged(bool value) { }

}

