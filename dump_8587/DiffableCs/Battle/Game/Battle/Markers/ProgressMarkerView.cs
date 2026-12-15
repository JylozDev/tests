namespace Game.Battle.Markers;

public class ProgressMarkerView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private MarkerView <MarkerView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private Image _progressImage; //Field offset: 0x28
	[SerializeField]
	private StateGroup _progressState; //Field offset: 0x30

	public private MarkerView MarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ProgressMarkerView() { }

	[CompilerGenerated]
	public MarkerView get_MarkerView() { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_MarkerView(MarkerView value) { }

	public void SetProgress(float value) { }

	public void SetProgressState(bool isComplete) { }

}

