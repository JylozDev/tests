namespace Game.Battle.Map;

public class VehicleMapMarkerView : MapMarkerView
{
	[SerializeField]
	private ColorPartyViewDescription _colorPartyViewDescription; //Field offset: 0x70
	[SerializeField]
	private float _partyArrowsSpacing; //Field offset: 0x78
	[Header("References")]
	[SerializeField]
	[Space]
	private GameObject _seatsContainer; //Field offset: 0x80
	[SerializeField]
	private List<SpriteRenderer> _seatViews; //Field offset: 0x88
	[CompilerGenerated]
	private readonly List<SpriteRenderer> <ActiveSeatRenderers>k__BackingField; //Field offset: 0x90
	private int _activeCount; //Field offset: 0x98

	public List<SpriteRenderer> ActiveSeatRenderers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleMapMarkerView() { }

	[CompilerGenerated]
	public List<SpriteRenderer> get_ActiveSeatRenderers() { }

	private void RecenterMarkers() { }

	[ContextMenu("SetMarkersPositions")]
	private void SetMarkersPositions() { }

	public void SetSeats(List<Int32> seats) { }

}

