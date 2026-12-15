namespace UnityEngine.Rendering.Sampling;

internal sealed class SamplingResources : IDisposable
{
	public enum ResourceType : int
	{
		BlueNoiseTextures = 1,
		SobolMatrices = 2,
		All = 3,
	}

	public static readonly UInt32[] sobolMatrices; //Field offset: 0x0
	private Texture2D m_SobolScramblingTile; //Field offset: 0x10
	private Texture2D m_SobolRankingTile; //Field offset: 0x18
	private Texture2D m_SobolOwenScrambled256Samples; //Field offset: 0x20
	private GraphicsBuffer m_SobolBuffer; //Field offset: 0x28

	private static SamplingResources() { }

	public SamplingResources() { }

	public static void Bind(CommandBuffer cmd, SamplingResources resources) { }

	public override void Dispose() { }

}

