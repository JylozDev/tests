namespace Game.Battle.Entities.Trader;

public class BarterAnimationView : MonoBehaviour
{
	[SerializeField]
	private TweenAnimation _openBarterAnimation; //Field offset: 0x20
	private float _target; //Field offset: 0x28
	private float _current; //Field offset: 0x2C
	private float _timeScale; //Field offset: 0x30

	public BarterAnimationView() { }

	private void Awake() { }

	public void CloseBarter() { }

	public void OpenBarter() { }

	public void Update() { }

}

