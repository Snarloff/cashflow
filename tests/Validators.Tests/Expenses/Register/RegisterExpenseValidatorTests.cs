using CashFlow.Application.UseCases.Expanses;
using CashFlow.Communication.Enums;
using CashFlow.Exception;
using CommonTestUtilities.Requests;
using FluentAssertions;

namespace Validators.Tests.Expenses.Register;

public class RegisterExpenseValidatorTests
{
    [Fact]
    public void Success()
    {
        // Arrange -> Configurar as instâncias necessárias para o teste
        var validator = new ExpanseValidator();
        var request = RequestRegisterExpenseJsonBuilder.Build();

        // Act -> Executar a ação que está sendo testada
        var result = validator.Validate(request);

        // Assert -> Verificar se o resultado é o esperado
        // Assert.True(result.IsValid, "Validation should succeed for valid expense request.");
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Error_Title_Empty(string? title)
    {
        // Arrange -> Configurar as instâncias necessárias para o teste
        var validator = new ExpanseValidator();
        var request = RequestRegisterExpenseJsonBuilder.Build();
        request.Title = title!;

        // Act -> Executar a ação que está sendo testada
        var result = validator.Validate(request);

        // Assert -> Verificar se o resultado é o esperado
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle().And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.TITLE_REQUIRED));
    }

    [Fact]
    public void Error_Date_Future()
    {
        // Arrange -> Configurar as instâncias necessárias para o teste
        var validator = new ExpanseValidator();
        var request = RequestRegisterExpenseJsonBuilder.Build();
        request.Date = DateTime.UtcNow.AddDays(1);

        // Act -> Executar a ação que está sendo testada
        var result = validator.Validate(request);

        // Assert -> Verificar se o resultado é o esperado
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle().And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.EXPANSES_CANNOT_FOR_THE_FUTURE));
    }

    [Fact]
    public void Error_Payment_Type_Invalid()
    {
        // Arrange -> Configurar as instâncias necessárias para o teste
        var validator = new ExpanseValidator();
        var request = RequestRegisterExpenseJsonBuilder.Build();
        request.PaymentType = (PaymentType)999;

        // Act -> Executar a ação que está sendo testada
        var result = validator.Validate(request);

        // Assert -> Verificar se o resultado é o esperado
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle().And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.PAYMENT_TYPE_INVALID));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-2)]
    [InlineData(-3)]
    /**
     *  Cada InlineData representa um cenário de teste diferente.
     *  Eles não rodam na ordem em que estão escritos, mas sim de forma "aleatória".
     */
    public void Error_Amount_Invalid(decimal amount)
    {
        // Arrange -> Configurar as instâncias necessárias para o teste
        var validator = new ExpanseValidator();
        var request = RequestRegisterExpenseJsonBuilder.Build();
        request.Amount = amount;

        // Act -> Executar a ação que está sendo testada
        var result = validator.Validate(request);

        // Assert -> Verificar se o resultado é o esperado
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle().And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.AMOUNT_MUST_BE_GREATER_THAN_ZERO));
    }
}
