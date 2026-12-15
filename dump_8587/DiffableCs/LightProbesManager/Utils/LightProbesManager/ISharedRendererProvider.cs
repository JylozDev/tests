namespace Utils.LightProbesManager;

public interface ISharedRendererProvider
{
	public static readonly List<Renderer> ReusedRenderersList; //Field offset: 0x0

	private static ISharedRendererProvider() { }

	public List<Renderer> GetRenderers() { }

}

