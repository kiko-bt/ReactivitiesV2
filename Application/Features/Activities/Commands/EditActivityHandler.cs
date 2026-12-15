using Application.Core;
using AutoMapper;

namespace Application.Features.Activities.Commands
{
    public class EditActivityHandler(IAppDbContext context, IMapper mapper) : ICommandHandler<EditActivityCommand, bool>
    {
        public async Task<bool> Handle(EditActivityCommand request, CancellationToken cancellationToken)
        {
            var activity = await context.Activities.FindAsync([request.Activity.Id], cancellationToken) ??
                throw new Exception("Cannot find activity");

            mapper.Map(request.Activity, activity);

            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
