namespace Tripolygon.UModelerX.Runtime;

public class GPUMemoryMananger
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public float removeTime; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <RemoveUnusedMemory>b__0(GPUMemoryContainer a) { }

	}

	internal abstract class GPUMemoryContainer
	{
		public float lastAccessTime; //Field offset: 0x10
		public bool isCapture; //Field offset: 0x14
		public bool releaseOnCollect; //Field offset: 0x15

		public override bool IsCapture
		{
			 get { } //Length: 5
			 set { } //Length: 107
		}

		public abstract bool IsValid
		{
			 get { } //Length: 0
		}

		protected GPUMemoryContainer() { }

		public abstract bool Compare(GPUMemoryInformation compare) { }

		public override void CreateContainer(GPUMemoryInformation memoryInfomation) { }

		public abstract void Dispose() { }

		protected virtual void Finalize() { }

		public override bool get_IsCapture() { }

		public abstract bool get_IsValid() { }

		public override void OnCapture() { }

		public override void OnRelase() { }

		public override void set_IsCapture(bool value) { }

	}

	internal interface GPUMemoryInformation
	{

		public bool Compare(GPUMemoryInformation compare) { }

	}

	internal class RenderTextureContainer : GPUMemoryContainer
	{
		internal struct RenderTextureInfomation : GPUMemoryInformation
		{
			public int widthPixel; //Field offset: 0x0
			public int heightPixel; //Field offset: 0x4
			public int depth; //Field offset: 0x8
			public RenderTextureFormat textureFormat; //Field offset: 0xC
			public RenderTextureReadWrite readWrite; //Field offset: 0x10

			public RenderTextureInfomation(int widthPixel, int heightPixel) { }

			public RenderTextureInfomation(int widthPixel, int heightPixel, int depth) { }

			public RenderTextureInfomation(int widthPixel, int heightPixel, int depth, RenderTextureFormat textureFormat, RenderTextureReadWrite readWrite) { }

			public override bool Compare(GPUMemoryInformation compare) { }

		}

		private RenderTexture renderTexture; //Field offset: 0x18
		public RenderTextureInfomation renderTextureInfomation; //Field offset: 0x20

		public int height
		{
			 get { } //Length: 4
		}

		public virtual bool IsValid
		{
			 get { } //Length: 80
		}

		public RenderTexture RenderTexture
		{
			 get { } //Length: 5
		}

		public int width
		{
			 get { } //Length: 4
		}

		public RenderTextureContainer() { }

		public virtual bool Compare(GPUMemoryInformation compare) { }

		public virtual void CreateContainer(GPUMemoryInformation memoryInfomation) { }

		public virtual void Dispose() { }

		public int get_height() { }

		public virtual bool get_IsValid() { }

		public RenderTexture get_RenderTexture() { }

		public int get_width() { }

		public virtual void OnRelase() { }

		public static RenderTexture op_Implicit(RenderTextureContainer d) { }

	}

	internal class Texture2DContainer : GPUMemoryContainer
	{
		internal struct Texture2DInformation : GPUMemoryInformation
		{
			public static Byte[] pngHeader; //Field offset: 0x0
			public static Byte[] pngIHDR; //Field offset: 0x8
			public int widthPixel; //Field offset: 0x0
			public int heightPixel; //Field offset: 0x4
			public TextureFormat textureFormat; //Field offset: 0x8
			public int mipCount; //Field offset: 0xC
			public bool linear; //Field offset: 0x10

			private static Texture2DInformation() { }

			public Texture2DInformation(int widthPixel, int heightPixel) { }

			public Texture2DInformation(int widthPixel, int heightPixel, TextureFormat textureFormat, bool mipChain, bool linear) { }

			public Texture2DInformation(int widthPixel, int heightPixel, TextureFormat textureFormat, int mipCount, bool linear) { }

			public Texture2DInformation(Byte[] pngData) { }

			public override bool Compare(GPUMemoryInformation compare) { }

		}

		private Texture2D texture2D; //Field offset: 0x18
		public Texture2DInformation texture2DInformation; //Field offset: 0x20

		public FilterMode filterMode
		{
			 get { } //Length: 29
			 set { } //Length: 30
		}

		public int height
		{
			 get { } //Length: 4
		}

		public virtual bool IsValid
		{
			 get { } //Length: 80
		}

		public Texture2D Texture2D
		{
			 get { } //Length: 5
		}

		public int width
		{
			 get { } //Length: 4
		}

		public Texture2DContainer() { }

		public void Apply() { }

		public virtual bool Compare(GPUMemoryInformation compare) { }

		public virtual void CreateContainer(GPUMemoryInformation memoryInfomation) { }

		public virtual void Dispose() { }

		public Byte[] EncodeToPNG() { }

		public FilterMode get_filterMode() { }

		public int get_height() { }

		public virtual bool get_IsValid() { }

		public Texture2D get_Texture2D() { }

		public int get_width() { }

		internal Color GetPixel(int v1, int v2) { }

		public Color[] GetPixels() { }

		public void LoadImage(Byte[] data) { }

		public static Texture2D op_Implicit(Texture2DContainer d) { }

		public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps = true) { }

		public void set_filterMode(FilterMode value) { }

		public void SetPixels32(Color32[] colors, int miplevel = 0) { }

		public void UpdateInfomation() { }

	}

	public const float RemoveTime = 10; //Field offset: 0x0
	private static GPUMemoryMananger mananger; //Field offset: 0x0
	private List<GPUMemoryContainer> containers; //Field offset: 0x10

	public GPUMemoryMananger() { }

	private void Clear() { }

	protected virtual void Finalize() { }

	private T Get(GPUMemoryInformation getProfile) { }

	public static GPUMemoryMananger GetMananger() { }

	public static T GetMemory(GPUMemoryInformation getProfile) { }

	private void Release(GPUMemoryContainer releaseContainer) { }

	public static void ReleaseMemory(GPUMemoryContainer releaseContainer) { }

	private void RemoveUnusedMemory() { }

}

