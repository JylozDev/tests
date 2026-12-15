namespace UnityEngine.Rendering.Universal;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.Universal", "Unity.RenderPipelines.Universal.Runtime", null)]
public struct Light2DBlendStyle
{
	public struct BlendFactors
	{
		public float multiplicative; //Field offset: 0x0
		public float additive; //Field offset: 0x4

	}

	public enum BlendMode : int
	{
		Additive = 0,
		Multiply = 1,
		Subtractive = 2,
	}

	public struct MaskChannelFilter
	{
		[CompilerGenerated]
		private Vector4 <mask>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Vector4 <inverted>k__BackingField; //Field offset: 0x10

		public private Vector4 inverted
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 11
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public private Vector4 mask
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 10
			[CompilerGenerated]
			private set { } //Length: 7
		}

		public MaskChannelFilter(Vector4 m, Vector4 i) { }

		[CompilerGenerated]
		[IsReadOnly]
		public Vector4 get_inverted() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Vector4 get_mask() { }

		[CompilerGenerated]
		private void set_inverted(Vector4 value) { }

		[CompilerGenerated]
		private void set_mask(Vector4 value) { }

	}

	public enum TextureChannel : int
	{
		None = 0,
		R = 1,
		G = 2,
		B = 3,
		A = 4,
		OneMinusR = 5,
		OneMinusG = 6,
		OneMinusB = 7,
		OneMinusA = 8,
	}

	public string name; //Field offset: 0x0
	[SerializeField]
	internal TextureChannel maskTextureChannel; //Field offset: 0x8
	[SerializeField]
	internal BlendMode blendMode; //Field offset: 0xC

	internal Vector2 blendFactors
	{
		internal get { } //Length: 77
	}

	internal MaskChannelFilter maskTextureChannelFilter
	{
		internal get { } //Length: 32
	}

	internal Vector2 get_blendFactors() { }

	internal MaskChannelFilter get_maskTextureChannelFilter() { }

}

