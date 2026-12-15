namespace Tripolygon.UModelerX.Runtime;

public class RiggingBoneBackup
{
	[SerializeField]
	public bool isSelected; //Field offset: 0x10
	[SerializeField]
	public Matrix4x4 matrix; //Field offset: 0x14
	[SerializeField]
	public Transform transform; //Field offset: 0x58
	[SerializeField]
	public int depth; //Field offset: 0x60
	[SerializeField]
	public int parentIndex; //Field offset: 0x64
	[SerializeField]
	public List<Int32> childrenIndices; //Field offset: 0x68

	public RiggingBoneBackup() { }

}

