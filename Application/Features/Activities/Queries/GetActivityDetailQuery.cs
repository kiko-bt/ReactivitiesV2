using Application.Core;
using Domain;

namespace Application.Features.Activities.Queries
{
    public record GetActivityDetailQuery(string Id) : IQuery<Activity?>;
}
