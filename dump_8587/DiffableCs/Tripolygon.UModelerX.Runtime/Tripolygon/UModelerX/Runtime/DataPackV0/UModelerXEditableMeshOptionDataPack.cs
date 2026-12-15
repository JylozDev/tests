namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct UModelerXEditableMeshOptionDataPack
{
	[Key(0)]
	public String[] optionNames; //Field offset: 0x0
	[Key(1)]
	public String[] optionValues; //Field offset: 0x8

	public void Deserialize(ref UModelerXEditableMeshOptions options) { }

	public void Serialize(UModelerXEditableMeshOptions options) { }

	private bool TryGetOptionValue(string optionName, out string optionValue) { }

}

