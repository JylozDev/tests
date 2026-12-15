namespace Tayx.Graphy;

public class G_GraphShader
{
	public const int ArrayMaxSizeFull = 512; //Field offset: 0x0
	public const int ArrayMaxSizeLight = 128; //Field offset: 0x0
	public int ArrayMaxSize; //Field offset: 0x10
	public Single[] ShaderArrayValues; //Field offset: 0x18
	public Image Image; //Field offset: 0x20
	private string Name; //Field offset: 0x28
	private string Name_Length; //Field offset: 0x30
	public float Average; //Field offset: 0x38
	private int m_averagePropertyId; //Field offset: 0x3C
	public float GoodThreshold; //Field offset: 0x40
	public float CautionThreshold; //Field offset: 0x44
	private int m_goodThresholdPropertyId; //Field offset: 0x48
	private int m_cautionThresholdPropertyId; //Field offset: 0x4C
	public Color GoodColor; //Field offset: 0x50
	public Color CautionColor; //Field offset: 0x60
	public Color CriticalColor; //Field offset: 0x70
	private int m_goodColorPropertyId; //Field offset: 0x80
	private int m_cautionColorPropertyId; //Field offset: 0x84
	private int m_criticalColorPropertyId; //Field offset: 0x88

	public G_GraphShader() { }

	public void InitializeShader() { }

	public void UpdateArray() { }

	public void UpdateAverage() { }

	public void UpdateColors() { }

	public void UpdatePoints() { }

	public void UpdateThresholds() { }

}

