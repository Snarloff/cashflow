namespace CashFlow.Application.UseCases.Expanses.Reports.Pdf;

public interface IGenerateExpensesReportPdfUseCase
{
    public Task<byte[]> Execute(DateOnly month);
}
