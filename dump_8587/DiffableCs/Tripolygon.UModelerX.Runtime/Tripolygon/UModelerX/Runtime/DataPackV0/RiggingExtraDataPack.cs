namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct RiggingExtraDataPack
{
	[Key(0)]
	public IRiggingBoneExtraDataPack[] collections; //Field offset: 0x0

	public void Deserialize(out RiggingExtraDataCollection riggingEnvelopeData) { }

	public void Serialize(RiggingExtraDataCollection riggingEnvelopeData) { }

}

