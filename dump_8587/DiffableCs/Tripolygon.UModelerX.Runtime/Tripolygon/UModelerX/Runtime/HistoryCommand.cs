namespace Tripolygon.UModelerX.Runtime;

public class HistoryCommand
{
	public int layerid; //Field offset: 0x10
	public string channel; //Field offset: 0x18

	public override int DrawHistoryCount
	{
		 get { } //Length: 6
	}

	public override bool ResetDrawHistoryCount
	{
		 get { } //Length: 3
	}

	public HistoryCommand() { }

	public override void Execute(TexturePaintData data) { }

	public override void ExecuteForPreview(TexturePaintData data, RenderTexture target) { }

	public override int get_DrawHistoryCount() { }

	public override bool get_ResetDrawHistoryCount() { }

}

