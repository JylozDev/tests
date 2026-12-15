namespace Tripolygon.UModelerX.Runtime;

public class RiggingExtraDataCollection
{
	[SerializeReference]
	private List<IRiggingBoneExtraData> collections; //Field offset: 0x10

	public List<IRiggingBoneExtraData> Collections
	{
		 get { } //Length: 5
	}

	public RiggingExtraDataCollection() { }

	public List<IRiggingBoneExtraData> get_Collections() { }

	public T GetExtraData() { }

	public void RemoveExtraData(IRiggingBoneExtraData inExtraData) { }

	public void RemoveExtraData() { }

	public void SetExtraData(IRiggingBoneExtraData inExtraData) { }

}

