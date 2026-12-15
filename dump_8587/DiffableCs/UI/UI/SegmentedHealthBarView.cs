namespace UI;

public class SegmentedHealthBarView : BaseHealthBarView
{
	[SerializeField]
	protected PaletteColor _increasePaletteColor; //Field offset: 0x40
	[SerializeField]
	protected PaletteColor _decreasePaletteColor; //Field offset: 0x48
	[SerializeField]
	private TwoBarsView[] _bars; //Field offset: 0x50
	[SerializeField]
	private bool _alwaysInCenter; //Field offset: 0x58
	private int _count; //Field offset: 0x5C
	private float _segmentLength; //Field offset: 0x60

	public SegmentedHealthBarView() { }

	protected virtual void ApplyColor(bool isIncrease) { }

	public void SetAmount(int segmentsCount, float amount) { }

	public void SetAmountInstantly(int segmentsCount, float amount) { }

	private void SetSegments(int segmentsCount) { }

	protected virtual void SetValue(float current, float target) { }

}

