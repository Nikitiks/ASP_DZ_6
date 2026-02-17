using ASP_DZ_6.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_DZ_6.Controllers
{
    public class VotesController : Controller
    {
        static private List<Vote> votes = new();
        public IActionResult Vote(int ideaId, string voter)
        {
            var idea = IdeasController.ideas.FirstOrDefault(i => i.Id == ideaId);

            if(idea == null)
            {
                return NotFound();
            }

            if(idea.Author == voter)
            {
                TempData["MessageError"] = "You cant vote for your idea";
                return RedirectToAction(nameof(Rating));
            }

            if(votes.Any(v => v.IdeaId == ideaId && v.Voter == voter))
            {
                TempData["MessageError"] = "You have already voted for this idea";
                return RedirectToAction(nameof(Rating));
            }

            votes.Add(new Vote { IdeaId = ideaId, Voter = voter });

            return RedirectToAction(nameof(Rating));
        }

        public IActionResult Rating()
        {
            var votesCount = votes.GroupBy(v => v.IdeaId)
                .Select(g => new { IdeaId = g.Key, Count = g.Count() })
                .ToList();
            var ideasRate = IdeasController.ideas.Select(i => new
            {
                Idea = i,
                VoteCount = votesCount.FirstOrDefault(v => v.IdeaId == i.Id)?.Count ?? 0
            }).OrderByDescending(i => i.VoteCount).ToList();

            return View(ideasRate);
        }
    }
}
