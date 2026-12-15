namespace DevToDev.Core.Internal.Domain.Entities.Events;

internal interface IEventEntity
{

	public string GetCode() { }

	public JObject GetJson() { }

}

