namespace Tayx.Graphy.Fps;

public class G_FpsMonitor : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Int16> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Update>b__25_0(short x, short y) { }

	}

	private Int16[] m_fpsSamples; //Field offset: 0x20
	private Int16[] m_fpsSamplesSorted; //Field offset: 0x28
	private short m_fpsSamplesCapacity; //Field offset: 0x30
	private short m_onePercentSamples; //Field offset: 0x32
	private short m_zero1PercentSamples; //Field offset: 0x34
	private short m_fpsSamplesCount; //Field offset: 0x36
	private short m_indexSample; //Field offset: 0x38
	private float m_unscaledDeltaTime; //Field offset: 0x3C
	[CompilerGenerated]
	private short <CurrentFPS>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private short <AverageFPS>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private short <OnePercentFPS>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private short <Zero1PercentFps>k__BackingField; //Field offset: 0x46

	public private short AverageFPS
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private short CurrentFPS
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private short OnePercentFPS
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private short Zero1PercentFps
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public G_FpsMonitor() { }

	private void Awake() { }

	[CompilerGenerated]
	public short get_AverageFPS() { }

	[CompilerGenerated]
	public short get_CurrentFPS() { }

	[CompilerGenerated]
	public short get_OnePercentFPS() { }

	[CompilerGenerated]
	public short get_Zero1PercentFps() { }

	private void Init() { }

	[CompilerGenerated]
	private void set_AverageFPS(short value) { }

	[CompilerGenerated]
	private void set_CurrentFPS(short value) { }

	[CompilerGenerated]
	private void set_OnePercentFPS(short value) { }

	[CompilerGenerated]
	private void set_Zero1PercentFps(short value) { }

	private void Update() { }

	public void UpdateParameters() { }

}

