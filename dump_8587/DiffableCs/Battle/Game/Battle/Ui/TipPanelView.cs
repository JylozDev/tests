namespace Game.Battle.Ui;

public class TipPanelView : MonoBehaviour
{
	[SerializeField]
	private Image Frame; //Field offset: 0x20
	[SerializeField]
	private TweenAnimation FrameNewStar; //Field offset: 0x28
	[SerializeField]
	private Image FullFrame; //Field offset: 0x30
	[SerializeField]
	private TweenAnimation BecomeRobberAnimation; //Field offset: 0x38

	public TipPanelView() { }

	public void SetBecomeRobberAnim(bool value) { }

	public void SetFrame(bool value) { }

	public void SetFrameAnim(bool value) { }

	public void SetFullFrame(bool value) { }

}

