namespace Game.Global.UI.Tooltip;

public class TooltipCumulativeProgressView : MonoBehaviour
{
	[SerializeField]
	private SlicedFilledImage _progressBar; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Int32, Int32> _progressText; //Field offset: 0x28

	public TooltipCumulativeProgressView() { }

	public void SetProgress(int current, int max) { }

}

