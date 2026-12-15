namespace Tripolygon.UModelerX.Runtime;

public interface IExtraPoolBackup
{

	public void Clear() { }

	public EdElemPool GetPool() { }

	public void SetPool(EdElemPool backupPool) { }

}

