namespace UI;

public class PitchGridLayoutGroup : GridLayoutGroup
{
	[SerializeField]
	public float m_SkewX; //Field offset: 0x80
	[SerializeField]
	public float m_SkewY; //Field offset: 0x84

	public PitchGridLayoutGroup() { }

	private void SetCellsAlongAxis(int axis) { }

	public virtual void SetLayoutHorizontal() { }

	public virtual void SetLayoutVertical() { }

}

