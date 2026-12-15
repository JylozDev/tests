namespace Game.Battle.EntityModel.Player.Debug;

public class DebugInventoryView : MonoBehaviour
{
	private const int _limit = 200; //Field offset: 0x0
	private static Queue<ValueTuple`2<Vector3, String>> _queue; //Field offset: 0x0

	private static DebugInventoryView() { }

	public DebugInventoryView() { }

	public static void DrawText(Vector3 position, string text) { }

}

