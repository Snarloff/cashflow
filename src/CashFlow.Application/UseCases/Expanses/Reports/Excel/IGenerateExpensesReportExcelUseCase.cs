namespace CashFlow.Application.UseCases.Expanses.Reports.Excel;

public interface IGenerateExpensesReportExcelUseCase
{
    Task<byte[]> Execute(DateOnly month);
}
