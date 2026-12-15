namespace Game.Battle.Markers.Markers3D.View.Components;

public class TextMarker3DViewComponent : MarkerTextView
{
	[SerializeField]
	private LocalizeStringEvent _textStringEvent; //Field offset: 0x20
	[SerializeField]
	private TMP_Text _text; //Field offset: 0x28

	public TextMarker3DViewComponent() { }

	public virtual void SetColor(Color value) { }

	public virtual void SetText(string text) { }

	public virtual void SetText(LocalizedString localizedText) { }

}

