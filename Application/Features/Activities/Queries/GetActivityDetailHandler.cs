using Application.Core;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Activities.Queries
{
    public class GetActivityDetailHandler(IAppDbContext context) : IQueryHandler<GetActivityDetailQuery, Activity?>
    {
        public async Task<Activity?> Handle(GetActivityDetailQuery request, CancellationToken cancellationToken)
        {
            return await context.Activities
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        }
    }
}
