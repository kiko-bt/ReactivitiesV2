using Application.Core;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Activities.Queries
{
    public class GetActivityListHandler(IAppDbContext context) : IQueryHandler<GetActivityListQuery, List<Activity>>
    {
        public async Task<List<Activity>> Handle(GetActivityListQuery request, CancellationToken cancellationToken)
        {
            return await context.Activities.AsNoTracking().ToListAsync(cancellationToken);
        }
    }
}
