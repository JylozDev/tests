namespace Models.Utils.Extensions;

public static class BattleCharacterShoulderViewExtensions
{

	public static Vector3 CalculateShoulderOffset(in Vector3 localShoulderOffset, in Quaternion heading, bool isLeftShoulderView) { }

	public static LeftShoulderViewInputDescription GetInputToSwitchState(bool leftShoulderViewState) { }

	public static bool GetStateByInput(LeftShoulderViewInputDescription input) { }

	public static Vector3 RecalculateLocalShoulderOffsetByLeftShoulderView(in Vector3 localShoulderOffset, bool isLeftShoulderView) { }

}

