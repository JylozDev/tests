//Type is in global namespace

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class CinematicBarsView : MonoBehaviour
{
	private const DrivenTransformProperties DrivenProperties = 16134; //Field offset: 0x0
	[SerializeField]
	private RectTransform _top; //Field offset: 0x20
	[SerializeField]
	private RectTransform _bottom; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Соотношение сторон кадра без полос. 2.28 даёт ~11% сверху и снизу на 16:9, 2.39 — классический скоуп.")]
	private float _targetAspect; //Field offset: 0x30
	[Range(0, 0.5)]
	[SerializeField]
	[Tooltip("Максимальная высота одной полосы в долях экрана — чтобы на 4:3 и уже не съедало кадр.")]
	private float _maxBar; //Field offset: 0x34
	[Range(0, 1)]
	[SerializeField]
	[Tooltip("Множитель высоты, можно анимировать в таймлайне (выезд/уезд полос).")]
	private float _amount; //Field offset: 0x38
	[Header("Авто-выезд по таймлайну (необязательно)")]
	[SerializeField]
	private PlayableDirector _director; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Та же камера, что ExitCamera у LocationIntroCinematicView. HUD появляется на середине её клипа — к этому моменту полосы уже уходят. Без камеры — к концу таймлайна.")]
	private CinemachineVirtualCamera _exitCamera; //Field offset: 0x48
	[SerializeField]
	private float _fadeIn; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Длительность ухода полос, сек. Уход заканчивается в момент появления HUD.")]
	private float _fadeOut; //Field offset: 0x54
	[SerializeField]
	[Tooltip("Сглаживание высоты в игре, сек. Гасит скачки в один кадр (сброс таймлайна, рывок времени после загрузки) и даёт мягкий выезд.")]
	private float _smoothTime; //Field offset: 0x58
	private RectTransform _rect; //Field offset: 0x60
	private DrivenRectTransformTracker _tracker; //Field offset: 0x68
	private float _appliedHeight; //Field offset: 0x6C
	private float _height; //Field offset: 0x70
	private float _heightVelocity; //Field offset: 0x74
	private bool _isFadingOut; //Field offset: 0x78
	private Nullable<Double> _hideTime; //Field offset: 0x80

	public CinematicBarsView() { }

	private float DirectorEnvelope() { }

	private Nullable<Double> FindExitCameraHudTime() { }

	private double GetHideTime() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnRectTransformDimensionsChange() { }

	private void Refresh(bool advance) { }

	private static void SetBar(RectTransform bar, float minY, float maxY) { }

}

