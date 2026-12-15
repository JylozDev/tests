namespace Game.Battle.Ui;

public class AimPointerImpactJitterView : MonoBehaviour
{
	[SerializeField]
	private Vector2 _randomPositionMaxOffset; //Field offset: 0x20
	[SerializeField]
	private float _randomRotationMaxRoll; //Field offset: 0x28
	[SerializeField]
	private RectTransform _rect; //Field offset: 0x30
	[SerializeField]
	private float _originalRoll; //Field offset: 0x38

	public AimPointerImpactJitterView() { }

	public void Hit() { }

}

