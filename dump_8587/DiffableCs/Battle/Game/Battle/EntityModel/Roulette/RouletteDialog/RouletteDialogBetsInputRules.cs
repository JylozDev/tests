namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public static class RouletteDialogBetsInputRules
{
	private static readonly int _rouletteLayerMask; //Field offset: 0x0
	private const float _maxDistance = 10; //Field offset: 0x0
	private static readonly RaycastHit[] _hitResults; //Field offset: 0x8

	private static RouletteDialogBetsInputRules() { }

	public static RouletteBetDescription GetBetAtScreenPoint(RouletteView rouletteView, Camera camera, Vector2 screenPoint) { }

}

