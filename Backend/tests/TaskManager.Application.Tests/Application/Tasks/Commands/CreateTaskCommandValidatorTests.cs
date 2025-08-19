using FluentAssertions;
using TaskManager.Application.Tasks.Commands.CreateTask;
using Xunit;

namespace TaskManager.Application.Tests.Application.Tasks.Commands
{
    public class CreateTaskCommandValidatorTests
    {
        private readonly CreateTaskCommandValidator _validator = new CreateTaskCommandValidator();

        [Fact]
        public void Validate_WithValidTitle_ShouldNotHaveValidationError()
        {
            
            var command = new CreateTaskCommand("Title valide");

            
            var result = _validator.Validate(command);

            
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_WithEmptyTitle_ShouldHaveValidationErrorForTitle()
        {
            
            var command = new CreateTaskCommand("");

            
            var result = _validator.Validate(command);

            
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == "Title");
        }
    }
}