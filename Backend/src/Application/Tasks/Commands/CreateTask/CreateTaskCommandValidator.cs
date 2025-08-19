using FluentValidation;

namespace TaskManager.Application.Tasks.Commands.CreateTask
{
    public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
    {
        public CreateTaskCommandValidator()
        {
            // Validation des règles métier pour la création d'une tâche
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("The title cannot be empty")
                .MaximumLength(200).WithMessage("The title cannot exceed 200 characters");
        }
    }
}