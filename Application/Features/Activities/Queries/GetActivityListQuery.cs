using Application.Core;
using Domain;

namespace Application.Features.Activities.Queries
{
    public record GetActivityListQuery() : IQuery<List<Activity>>;
}
