namespace Game.Battle.Ui;

public class AimImpactTween : FloatTweenAnimation
{
	[SerializeField]
	private RectTransform[] _lines; //Field offset: 0x48
	private float _factor; //Field offset: 0x50

	public AimImpactTween() { }

	public void Play(float factor) { }

	protected virtual void SetValue(float value) { }

}

