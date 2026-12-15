namespace Game.Battle.EntityModel.Player.Debug;

public class DebugShotsView : MonoBehaviour
{
	private const float _gizmoDrawDuration = 0,01; //Field offset: 0x0
	[SerializeField]
	private bool _enabled; //Field offset: 0x20
	[SerializeField]
	private bool _clear; //Field offset: 0x21
	[SerializeField]
	private long _shotsCount; //Field offset: 0x28
	[SerializeField]
	private string _renderedShotIndex; //Field offset: 0x30
	[SerializeField]
	private string _renderedTickIndex; //Field offset: 0x38
	[Range(0, 1)]
	[SerializeField]
	private float _tickProgress; //Field offset: 0x40
	[SerializeField]
	private bool _renderClient; //Field offset: 0x44
	[SerializeField]
	private bool _renderServer; //Field offset: 0x45
	private ShotDebugInfoPair _previous; //Field offset: 0x48
	private readonly ColorScheme _clientColorScheme; //Field offset: 0x50
	private readonly ColorScheme _serverColorScheme; //Field offset: 0x58
	private readonly IPlayerHitBoxDebugRenderer _renderer; //Field offset: 0x60

	public bool IsEnabled
	{
		 get { } //Length: 5
	}

	public DebugShotsView() { }

	private void Clear(DebugShotsData debugShotsData) { }

	public bool get_IsEnabled() { }

	private void RenderShot(ShotDebugInfo shotDebugInfo, ColorScheme colorScheme) { }

	private void RenderShotPair(ShotDebugInfoPair shotDebugInfoPair) { }

	private void RenderShotPart(ShotPartDebugInfo shotPart, ColorScheme colorScheme) { }

	private void SetShotGameObjectsActive(GameObject[] gameObjects, bool value) { }

	private bool TryGetShotToRender(DebugShotsData debugShotsData, out int shotIndex, out long tickIndex) { }

	private void UpdateUi(DebugShotsData debugShotsData, bool hasShotToRender, long shotIndex, long tickIndex) { }

	public void UpdateWithModel(DebugShotsData debugShotsData) { }

}

