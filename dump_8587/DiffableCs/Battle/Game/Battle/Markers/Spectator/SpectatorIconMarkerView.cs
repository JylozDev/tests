namespace Game.Battle.Markers.Spectator;

public class SpectatorIconMarkerView : MonoBehaviour
{
	[SerializeField]
	private Animation _attentionAnimation; //Field offset: 0x20
	[SerializeField]
	private StateGroup _iconState; //Field offset: 0x28

	public SpectatorIconMarkerView() { }

	public void ResetView() { }

	public void SetState(SpectatorState state) { }

}

