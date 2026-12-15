namespace Utils.MinimapRenderer;

public class MinimapRenderersModel
{
	[CompilerGenerated]
	private readonly HashSet<Renderer> <Renderers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<Renderer> <RenderersOnBorder>k__BackingField; //Field offset: 0x18

	public HashSet<Renderer> Renderers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Renderer> RenderersOnBorder
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MinimapRenderersModel() { }

	public void Add(Renderer renderer) { }

	public void AddOnBoard(Renderer renderer) { }

	public void AddOnBoardRange(List<Renderer> renders) { }

	public void AddRange(List<Renderer> renderers) { }

	public void Clear() { }

	[CompilerGenerated]
	public HashSet<Renderer> get_Renderers() { }

	[CompilerGenerated]
	public HashSet<Renderer> get_RenderersOnBorder() { }

}

