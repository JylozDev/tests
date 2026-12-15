namespace Game.Battle.Ui.HUD.Compass;

public class CompassView : MonoBehaviour
{
	internal class Azimuth
	{
		[CompilerGenerated]
		[SerializeField]
		private float <Yaw>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private CompassMarkerView <Marker>k__BackingField; //Field offset: 0x18

		public private CompassMarkerView Marker
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private float Yaw
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public Azimuth() { }

		[CompilerGenerated]
		public CompassMarkerView get_Marker() { }

		[CompilerGenerated]
		public float get_Yaw() { }

		[CompilerGenerated]
		private void set_Marker(CompassMarkerView value) { }

		[CompilerGenerated]
		private void set_Yaw(float value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private RectTransform <ContainerLow>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <ContainerHigh>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <AzimuthAlphaCurve>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <MarkerAlphaCurve>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <MarkerScaleBySqrDistanceCurve>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Azimuth[] <Azimuths>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private CompassArrowView <LeftArrow>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private CompassArrowView <RightArrow>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private float <LeftArrowThreshold>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private float <RightArrowThreshold>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private float <ContainerWidth>k__BackingField; //Field offset: 0x68

	public private AnimationCurve AzimuthAlphaCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Azimuth[] Azimuths
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform ContainerHigh
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform ContainerLow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float ContainerWidth
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private CompassArrowView LeftArrow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float LeftArrowThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private AnimationCurve MarkerAlphaCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationCurve MarkerScaleBySqrDistanceCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompassArrowView RightArrow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float RightArrowThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CompassView() { }

	private void Awake() { }

	[CompilerGenerated]
	public AnimationCurve get_AzimuthAlphaCurve() { }

	[CompilerGenerated]
	public Azimuth[] get_Azimuths() { }

	[CompilerGenerated]
	public RectTransform get_ContainerHigh() { }

	[CompilerGenerated]
	public RectTransform get_ContainerLow() { }

	[CompilerGenerated]
	public float get_ContainerWidth() { }

	[CompilerGenerated]
	public CompassArrowView get_LeftArrow() { }

	[CompilerGenerated]
	public float get_LeftArrowThreshold() { }

	[CompilerGenerated]
	public AnimationCurve get_MarkerAlphaCurve() { }

	[CompilerGenerated]
	public AnimationCurve get_MarkerScaleBySqrDistanceCurve() { }

	[CompilerGenerated]
	public CompassArrowView get_RightArrow() { }

	[CompilerGenerated]
	public float get_RightArrowThreshold() { }

	[CompilerGenerated]
	private void set_AzimuthAlphaCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_Azimuths(Azimuth[] value) { }

	[CompilerGenerated]
	private void set_ContainerHigh(RectTransform value) { }

	[CompilerGenerated]
	private void set_ContainerLow(RectTransform value) { }

	[CompilerGenerated]
	private void set_ContainerWidth(float value) { }

	[CompilerGenerated]
	private void set_LeftArrow(CompassArrowView value) { }

	[CompilerGenerated]
	private void set_LeftArrowThreshold(float value) { }

	[CompilerGenerated]
	private void set_MarkerAlphaCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_MarkerScaleBySqrDistanceCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_RightArrow(CompassArrowView value) { }

	[CompilerGenerated]
	private void set_RightArrowThreshold(float value) { }

}

