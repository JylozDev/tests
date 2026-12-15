//Type is in global namespace

public class WwiseChildModifiedInfo : JsonSerializable
{
	public WwiseObjectInfoJsonObject parent; //Field offset: 0x10
	public WwiseObjectInfoJsonObject child; //Field offset: 0x18
	public WwiseObjectInfo parentInfo; //Field offset: 0x20
	public WwiseObjectInfo childInfo; //Field offset: 0x70

	public WwiseChildModifiedInfo() { }

	public void ParseInfo() { }

}

