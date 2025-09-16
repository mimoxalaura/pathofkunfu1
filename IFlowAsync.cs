using System.Threading;
using Cysharp.Threading.Tasks;

public interface IFlowAsync
{
	UniTask FlowAsync(CancellationToken ctk);
}
