namespace Utils.SoftwareOcclusionCulling;

[CreateAssetMenu(fileName = "SoftwareOcclusionCullingSettings", menuName = "ScriptableObjects/SoftwareOcclusionCulling/Settings")]
public class SoftwareOcclusionCullingSettings : ScriptableObject
{
	internal const int BucketCountX = 8; //Field offset: 0x0
	internal const int BucketCountY = 4; //Field offset: 0x0
	[SerializeField]
	private bool _conservativeCullingMode; //Field offset: 0x18
	[SerializeField]
	private int2 _notConservativeBufferSize; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private int <FirstBufferUsedForOcclusion>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private int <SecondBufferUsedForOcclusion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private int <ThirdBufferUsedForOcclusion>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private int <OcclusionBufferCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <AlwaysShowRenderersInRadius>k__BackingField; //Field offset: 0x34

	public private float AlwaysShowRenderersInRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private int FirstBufferUsedForOcclusion
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int OcclusionBufferCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int SecondBufferUsedForOcclusion
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int ThirdBufferUsedForOcclusion
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SoftwareOcclusionCullingSettings() { }

	[CompilerGenerated]
	public float get_AlwaysShowRenderersInRadius() { }

	[CompilerGenerated]
	public int get_FirstBufferUsedForOcclusion() { }

	[CompilerGenerated]
	public int get_OcclusionBufferCount() { }

	[CompilerGenerated]
	public int get_SecondBufferUsedForOcclusion() { }

	[CompilerGenerated]
	public int get_ThirdBufferUsedForOcclusion() { }

	public int2 GetOcclusionBufferSize(int screenWidth, int screenHeight, out float2 viewportSize) { }

	private static int RoundUpToMultiple(int value, int multiple) { }

	[CompilerGenerated]
	private void set_AlwaysShowRenderersInRadius(float value) { }

	[CompilerGenerated]
	private void set_FirstBufferUsedForOcclusion(int value) { }

	[CompilerGenerated]
	private void set_OcclusionBufferCount(int value) { }

	[CompilerGenerated]
	private void set_SecondBufferUsedForOcclusion(int value) { }

	[CompilerGenerated]
	private void set_ThirdBufferUsedForOcclusion(int value) { }

}

