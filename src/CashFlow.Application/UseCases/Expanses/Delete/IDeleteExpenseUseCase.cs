namespace CashFlow.Application.UseCases.Expanses.Delete;

public interface IDeleteExpenseUseCase
{
    public Task Execute(long id);
}
