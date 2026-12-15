namespace Tripolygon.UModelerX.UModelerClassic;

public class HotspotLayout : ScriptableObject
{
	public Texture2D texture; //Field offset: 0x18
	public List<Hotspot> hotspotList; //Field offset: 0x20
	public int selectedHotspotIndex; //Field offset: 0x28

	public HotspotLayout() { }

}

