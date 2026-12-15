using Application.Core;
using Domain;

namespace Application.Features.Activities.Commands
{
    public record EditActivityCommand(Activity Activity) : ICommand<bool>;
}
