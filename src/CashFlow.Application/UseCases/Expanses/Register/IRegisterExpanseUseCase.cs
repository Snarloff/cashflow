using CashFlow.Communication.Requests;
using CashFlow.Communication.Responses;

namespace CashFlow.Application.UseCases.Expanses.Register;

public interface IRegisterExpanseUseCase
{
    Task<ResponseRegisteredExpanseJson> Execute(RequestExpenseJson request);
}
