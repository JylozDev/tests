namespace Tripolygon.UModeler.Loggings;

public interface ILogAppender
{

	public void Append(UMLogInfo logInfo, AppendContext appendContext) { }

}

