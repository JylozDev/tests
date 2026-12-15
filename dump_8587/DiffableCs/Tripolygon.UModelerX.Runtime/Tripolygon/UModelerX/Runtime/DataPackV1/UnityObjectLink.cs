namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct UnityObjectLink
{
	[Key(0)]
	public string unityGUID; //Field offset: 0x0
	[Key(1)]
	public long unityLocalFileID; //Field offset: 0x8
	[Key(2)]
	public string unityPath; //Field offset: 0x10

	public void Deserialize(out object unityObject) { }

	public void Deserialize(out T unityObject) { }

	public void Serialize(object unityObject) { }

}

