using Application.Core;

namespace Application.Features.Activities.Commands
{
    public record DeleteActivityCommand(string Id) : ICommand<bool>;
}
