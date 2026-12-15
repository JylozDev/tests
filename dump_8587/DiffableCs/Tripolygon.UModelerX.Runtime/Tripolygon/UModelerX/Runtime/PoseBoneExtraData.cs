namespace Tripolygon.UModelerX.Runtime;

public class PoseBoneExtraData : IRiggingBoneExtraData
{
	[SerializeField]
	public List<Int32> slot; //Field offset: 0x10
	[SerializeField]
	public List<Vector3> transform; //Field offset: 0x18

	public PoseBoneExtraData() { }

	public int Clear(int slot) { }

	internal PoseBoneExtraData Clone() { }

	private int FindSlot(int slot) { }

	public void Get(int slot, out Vector3 translate, out Vector3 rotation, out Vector3 scale) { }

	public void Init() { }

	public bool IsEmpty(int slot) { }

	public void Set(int slot, Vector3 translate, Vector3 rotation, Vector3 scale) { }

}

