namespace Game.Battle.Map;

public class MarkerHeightIndicatorView : MonoBehaviour, IComponentContent
{
	private const float _heightIndicatorOffset = 0,125; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private SpriteRenderer <Renderer>k__BackingField; //Field offset: 0x20
	[EnumInfo(typeof(HeightDifference))]
	[SerializeField]
	private EnumStateElement<HeightDifference> _heightDifferenceState; //Field offset: 0x28
	private float _higherPositionY; //Field offset: 0x30
	private float _lowerPositionY; //Field offset: 0x34
	private HeightDifference _currentHeight; //Field offset: 0x38

	public private SpriteRenderer Renderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MarkerHeightIndicatorView() { }

	[CompilerGenerated]
	public SpriteRenderer get_Renderer() { }

	public void RecalculateRelativePositions(SpriteRenderer markerRenderer) { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_Renderer(SpriteRenderer value) { }

	public void SetHeightDifferenceState(HeightDifference diff) { }

}

