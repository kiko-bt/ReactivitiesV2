using Application.Features.Activities.Commands;
using Application.Features.Activities.Queries;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class ActivitiesController : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<Activity>>> GetActivities(CancellationToken cancellationToken)
        {
            return await Sender.Send(new GetActivityListQuery(), cancellationToken);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Activity>> GetActivityDetail(string id, CancellationToken cancellationToken)
        {
            var activity = await Sender.Send(new GetActivityDetailQuery(id), cancellationToken);

            if (activity == null) return NotFound();

            return activity;
        }

        [HttpPost]
        public async Task<ActionResult<string>> CreateActivity(Activity activity, CancellationToken cancellationToken)
        {
            return await Sender.Send(new CreateActivityCommand(activity), cancellationToken);
        }

        [HttpPut]
        public async Task<ActionResult> EditActivity(Activity activity, CancellationToken cancellationToken)
        {
            await Sender.Send(new EditActivityCommand(activity), cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteActivity(string id, CancellationToken cancellationToken)
        {
            await Sender.Send(new DeleteActivityCommand(id), cancellationToken);

            return Ok();
        }
    }
}
