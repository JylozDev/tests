namespace Game.Battle.Markers.Markers3D.View.Components;

public class AlphaMarker3DViewComponent : MarkerAlphaView
{
	[SerializeField]
	private List<SpriteRenderer> _renderers; //Field offset: 0x28
	[SerializeField]
	private List<TMP_Text> _texts; //Field offset: 0x30
	[SerializeField]
	private List<CanvasGroup> _canvasGroups; //Field offset: 0x38
	private List<Single> _initialRenderersAlphas; //Field offset: 0x40
	private List<Single> _initialTextsAlphas; //Field offset: 0x48
	private List<Single> _initialCanvasAlphas; //Field offset: 0x50

	public AlphaMarker3DViewComponent() { }

	private void Awake() { }

	public virtual void SetAlpha(float value) { }

}

