using Application.Core;
using Domain;

namespace Application.Features.Activities.Commands
{
    public record CreateActivityCommand(Activity Activity) : ICommand<string>;
}
