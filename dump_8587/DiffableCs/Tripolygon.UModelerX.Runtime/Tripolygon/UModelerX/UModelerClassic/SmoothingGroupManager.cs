namespace Tripolygon.UModelerX.UModelerClassic;

public class SmoothingGroupManager
{
	[SerializeField]
	private List<SmoothingGroup> smoothing_groups_; //Field offset: 0x10
	[SerializeField]
	private Byte[] smoothingGroupStream_; //Field offset: 0x18

	public SmoothingGroupManager() { }

	public void AfterDeserialize(int editMeshVersion) { }

}

