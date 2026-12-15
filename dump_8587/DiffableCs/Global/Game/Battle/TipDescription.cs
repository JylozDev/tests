namespace Game.Battle;

public struct TipDescription
{
	[Tooltip("Минимальный срок(включительно) заключения с которого совет активны.")]
	public int MinImprisonment; //Field offset: 0x0
	[Tooltip("Максимальный срок(включительно) заключения с которого совет активны. Если задать 0, то нет ограничения на max срок.")]
	public int MaxImprisonment; //Field offset: 0x4
	public Text Description; //Field offset: 0x8

}

