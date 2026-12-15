//Type is in global namespace

public class WwiseRenameInfo : JsonSerializable
{
	public WwiseObjectInfoJsonObject object; //Field offset: 0x10
	public string newName; //Field offset: 0x18
	public string oldName; //Field offset: 0x20
	public WwiseObjectInfo objectInfo; //Field offset: 0x28

	public WwiseRenameInfo() { }

	public void ParseInfo() { }

}

