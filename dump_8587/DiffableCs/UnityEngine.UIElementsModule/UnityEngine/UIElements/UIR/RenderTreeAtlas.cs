namespace UnityEngine.UIElements.UIR;

internal static class RenderTreeAtlas
{
	internal struct AtlasBlock
	{
		public int width; //Field offset: 0x0
		public int height; //Field offset: 0x4
		public RectInt rect; //Field offset: 0x8
		public Rect uvRect; //Field offset: 0x18
		public RenderTexture texture; //Field offset: 0x28

		public AtlasBlock(int w, int h, RectInt r, Rect uv) { }

	}


	public static int maxBlockHeight
	{
		 get { } //Length: 19
	}

	public static int maxBlockWidth
	{
		 get { } //Length: 19
	}

	public static bool CreateTextureForAtlasBlock(ref AtlasBlock block, bool forceGammaRendering, out bool allocatedNewTexture) { }

	public static int get_maxBlockHeight() { }

	public static int get_maxBlockWidth() { }

	public static bool ReserveSize(int width, int height, out AtlasBlock block) { }

}

