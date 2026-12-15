using Application.Core;

namespace Application.Features.Activities.Commands
{
    public class CreateActivityHandler(IAppDbContext context) : ICommandHandler<CreateActivityCommand, string>
    {
        public async Task<string> Handle(CreateActivityCommand request, CancellationToken cancellationToken)
        {
            context.Activities.Add(request.Activity);

            await context.SaveChangesAsync(cancellationToken);

            return request.Activity.Id;
        }
    }
}
