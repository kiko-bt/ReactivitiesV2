using Application.Core;

namespace Application.Features.Activities.Commands
{
    public class DeleteActivityHandler(IAppDbContext context) : ICommandHandler<DeleteActivityCommand, bool>
    {
        public async Task<bool> Handle(DeleteActivityCommand request, CancellationToken cancellationToken)
        {
            var activity = await context.Activities.FindAsync([request.Id], cancellationToken) ?? 
                throw new Exception("Cannot find activity");

            context.Activities.Remove(activity);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
