namespace ClientCore.BattleIncomingPackets.Model;

public interface IBattleDataPacketsModel
{

	public void AddDiff(long currentTick, T item, long fromTick, long toTick) { }

	public void AddWhole(T item, long tick) { }

	public void CleanUp(long currentTick) { }

	public void GetPackets(List<T> result) { }

}

