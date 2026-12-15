namespace Tripolygon.UModelerX.Runtime;

public class HotspotRule
{
	[NonReorderable]
	public HotspotLayout parentLayoutData; //Field offset: 0x10
	[SerializeField]
	public bool enableRule; //Field offset: 0x18

	public HotspotRule() { }

	public override HotspotRule Clone() { }

	public override void Copy(HotspotRule source) { }

	public override HotspotRule InitRule(UModelerXHotspot ActiveHotspot, HotspotLayout hotspotLayout) { }

}

