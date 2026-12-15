//Type is in global namespace

public struct WwiseObjectInfo
{
	public Guid objectGUID; //Field offset: 0x0
	public Guid parentID; //Field offset: 0x10
	public string name; //Field offset: 0x20
	public WwiseObjectType type; //Field offset: 0x28
	public int childrenCount; //Field offset: 0x2C
	public string path; //Field offset: 0x30
	public string workUnitType; //Field offset: 0x38
	public string filePath; //Field offset: 0x40
	public string soundbankBnkFilePath; //Field offset: 0x48

}

