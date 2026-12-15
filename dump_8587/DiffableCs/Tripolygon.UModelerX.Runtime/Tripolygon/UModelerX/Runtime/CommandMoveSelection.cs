namespace Tripolygon.UModelerX.Runtime;

public class CommandMoveSelection : SelectionHistoryCommand
{
	public Vector2 offsetUV; //Field offset: 0x28
	public Vector2[] newQuadCorners; //Field offset: 0x30

	public CommandMoveSelection() { }

	public CommandMoveSelection(int layerid, string channel, SelectionSnapshot beforeState) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target) { }

	private void RefreshLayerAfterExecute(TexturePaintData texturePaintData) { }

}

