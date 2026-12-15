namespace Tripolygon.UModelerX.UModelerClassic;

public class EditableMesh
{
	public int editMeshVersion; //Field offset: 0x10
	[FormerlySerializedAs("main_polygons_")]
	public List<SimplePolygon> mainPolygons_; //Field offset: 0x18
	public Byte[] mainPolygonsStream; //Field offset: 0x20
	[FormerlySerializedAs("sub_polygons_")]
	public List<SimplePolygon> subPolygons_; //Field offset: 0x28
	[FormerlySerializedAs("smoothing_groups")]
	[FormerlySerializedAs("smoothingGroups")]
	public SmoothingGroupManager smoothingGroups_; //Field offset: 0x30
	[FormerlySerializedAs("uvIslandManager")]
	public UVIslandManager uvIslandManager_; //Field offset: 0x38
	[FormerlySerializedAs("polygonGroupManager")]
	public PolygonGroupManager polygonGroupManager_; //Field offset: 0x40
	public ulong activePolygonGroupId; //Field offset: 0x48

	public int EditMeshVersion
	{
		 get { } //Length: 95
	}

	public EditableMesh() { }

	public void AfterDeserialize() { }

	public int get_EditMeshVersion() { }

}

