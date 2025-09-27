using CashFlow.Communication.Responses;

namespace CashFlow.Application.UseCases.Expanses.GetById;

public interface IGetExpenseByIdUseCase
{
    public Task<ResponseExpenseJson> Execute(long id);
}
