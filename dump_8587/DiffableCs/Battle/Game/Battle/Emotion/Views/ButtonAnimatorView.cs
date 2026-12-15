namespace Game.Battle.Emotion.Views;

public class ButtonAnimatorView : MonoBehaviour
{
	private static readonly int Highlighted; //Field offset: 0x0
	private static readonly int Normal; //Field offset: 0x4
	private static readonly int Pressed; //Field offset: 0x8
	private static readonly int Disabled; //Field offset: 0xC
	[SerializeField]
	private Animator _animator; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28

	private static ButtonAnimatorView() { }

	public ButtonAnimatorView() { }

	private void OnEnable() { }

	public void SetActive(bool isActive) { }

	public void SetForceActive(bool isActive) { }

	public void SetHover() { }

	public void SetNormal() { }

	public void SetPressed() { }

	private void UpdateActive() { }

}

