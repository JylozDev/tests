namespace Game.Battle.Ui;

public class InterpolatorView : MonoBehaviour
{
	[SerializeField]
	private SlicedFilledImage _progress; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Время в ms, за которое заполнится весь прогресс")]
	private float _duration; //Field offset: 0x28
	private float _to; //Field offset: 0x2C

	private bool IsUpdate
	{
		private get { } //Length: 132
	}

	public InterpolatorView() { }

	private bool get_IsUpdate() { }

	public void SetProgress(float to, bool isForce = false) { }

	private void Update() { }

}

