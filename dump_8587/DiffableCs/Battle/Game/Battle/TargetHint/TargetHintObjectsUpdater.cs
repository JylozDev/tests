namespace Game.Battle.TargetHint;

public class TargetHintObjectsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HintParamsModel> <>9__14_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal HintParamsModel <.ctor>b__14_1() { }

	}

	private const float _minSqrMagnitude = 0,002; //Field offset: 0x0
	private const float _maxSqrMagnitude = 0,2; //Field offset: 0x0
	private readonly TargetModel _targetModel; //Field offset: 0x10
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x18
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly TargetHintViewDescriptions _targetHintViewDescriptions; //Field offset: 0x30
	private readonly Camera _camera; //Field offset: 0x38
	private readonly Dictionary<ITargetObject, HintParamsModel> _targetObjectParameters; //Field offset: 0x40
	private readonly LinkedList<ITargetObject> _raycastQueue; //Field offset: 0x48
	private readonly int _layerMask; //Field offset: 0x50
	private readonly List<ITargetObject> _toRemoveTargetObject; //Field offset: 0x58
	private readonly List<ITargetObject> _closestHints; //Field offset: 0x60
	private readonly ObjectPool<HintParamsModel> _hintParamsPool; //Field offset: 0x68

	public TargetHintObjectsUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, Camera camera, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__14_0() { }

	public override void Update() { }

	private void UpdateAlpha(HintParamsModel hintParamsModel) { }

}

