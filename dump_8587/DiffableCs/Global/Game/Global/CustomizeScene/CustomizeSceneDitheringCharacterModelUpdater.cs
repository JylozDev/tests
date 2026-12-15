namespace Game.Global.CustomizeScene;

public class CustomizeSceneDitheringCharacterModelUpdater : IUpdater
{
	private const float _ditheringSpeed = 0,3; //Field offset: 0x0
	private readonly DitheringModel _maleDithering; //Field offset: 0x10
	private readonly DitheringModel _femaleDithering; //Field offset: 0x18

	public CustomizeSceneDitheringCharacterModelUpdater(DitheringModel maleDithering, DitheringModel femaleDithering) { }

	public override void Update() { }

}

