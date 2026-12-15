namespace Game.Battle.Markers.Scream;

public class ScreamMarkerView : MonoBehaviour, IComponentContent
{
	[SerializeField]
	private float scale; //Field offset: 0x20
	[SerializeField]
	private float playerScale; //Field offset: 0x24
	[SerializeField]
	private Animation _animation; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private MarkerView <MarkerView>k__BackingField; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public private MarkerView MarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ScreamMarkerView() { }

	[CompilerGenerated]
	public MarkerView get_MarkerView() { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_MarkerView(MarkerView value) { }

	public void SetCharacterScale() { }

	public void SetPlayerScale() { }

	public void SetVisible(bool isVisible) { }

}

