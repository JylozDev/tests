namespace Game.Battle.Markers;

public class CapturePointMarkerView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private PingMarkerView <PingMarkerView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private Image _progressImage; //Field offset: 0x28
	[SerializeField]
	private StateElementBase _visualState; //Field offset: 0x30

	public private PingMarkerView PingMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CapturePointMarkerView() { }

	[CompilerGenerated]
	public PingMarkerView get_PingMarkerView() { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_PingMarkerView(PingMarkerView value) { }

	public void SetClanBattleFlagState(ClanBattleFlagState state) { }

	public void SetProgress(float value) { }

}

