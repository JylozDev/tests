//Type is in global namespace

public class WwiseObjectInfoJsonObject : IComparable
{
	public string id; //Field offset: 0x10
	public WwiseObjectInfoParent parent; //Field offset: 0x18
	public string name; //Field offset: 0x20
	public string type; //Field offset: 0x28
	public int childrenCount; //Field offset: 0x30
	public string path; //Field offset: 0x38
	public string filePath; //Field offset: 0x40
	public string workunitType; //Field offset: 0x48
	public string soundbankBnkFilePath; //Field offset: 0x50

	public WwiseObjectInfoJsonObject() { }

	public override int CompareTo(object obj) { }

	public static WwiseObjectInfo op_Implicit(WwiseObjectInfoJsonObject info) { }

	public static WwiseObjectInfo ToObjectInfo(WwiseObjectInfoJsonObject info) { }

}

