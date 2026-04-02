using FluentValidation;
using FOV.Application.Common.Behaviours;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FOV.Application.Tests;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Handle_Should_NotThrow_WhenValidationErrorHasEmptyPropertyName()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IValidator<TestRequest>, EmptyPropertyValidator>();

        var provider = services.BuildServiceProvider();
        var behavior = new ValidationBehavior<TestRequest, string>(provider, NullLogger<ValidationBehavior<TestRequest, string>>.Instance);

        var exception = await Assert.ThrowsAsync<FOV.Application.Common.Exceptions.AppException>(() =>
            behavior.Handle(new TestRequest(), () => Task.FromResult("ok"), CancellationToken.None));

        Assert.Single(exception.FieldErrors);
        Assert.Equal(string.Empty, exception.FieldErrors[0].Field);
    }

    private sealed record TestRequest : IRequest<string>;

    private sealed class EmptyPropertyValidator : AbstractValidator<TestRequest>
    {
        public EmptyPropertyValidator()
        {
            RuleFor(x => x)
                .Custom((_, context) => context.AddFailure(string.Empty, "invalid"));
        }
    }
}
