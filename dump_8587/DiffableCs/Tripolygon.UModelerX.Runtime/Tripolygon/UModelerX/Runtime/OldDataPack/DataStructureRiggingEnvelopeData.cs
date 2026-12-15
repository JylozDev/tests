namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public struct DataStructureRiggingEnvelopeData
{
	[SerializeField]
	public bool IsEnable; //Field offset: 0x0
	[SerializeField]
	public Vector3 startPosition; //Field offset: 0x4
	[SerializeField]
	public Vector3 endPosition; //Field offset: 0x10
	[SerializeField]
	public float startRadius; //Field offset: 0x1C
	[SerializeField]
	public float endRadius; //Field offset: 0x20
	[SerializeField]
	public float startInnerRadius; //Field offset: 0x24
	[SerializeField]
	public float endInnerRadius; //Field offset: 0x28

}

