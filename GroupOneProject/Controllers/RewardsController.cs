using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GroupOneProject.Controllers;

[Authorize]
[Route("api/[controller]")]
public class RewardsController(IRewardService rewards, RewardClaimCoordinator claims) : CampusController
{
    [HttpGet]
    public IActionResult List() => Ok(rewards.GetAllRewards().Select(r =>
        new { rewardId = r.RewardID, name = r.RewardName, r.Cost, r.Quantity }).ToArray());

    [Authorize(Policy = AdminPolicy)]
    [HttpPost]
    public IActionResult Create(RewardRequest input)
    {
        var reward = new Reward(Guid.NewGuid(), input.Name.Trim(), input.Cost, input.Quantity);
        rewards.AddReward(reward);
        return Ok(new { rewardId = reward.RewardID });
    }

    [Authorize(Policy = AdminPolicy)]
    [HttpPost("{rewardId:guid}/stock")]
    public IActionResult ChangeStock(Guid rewardId, StockRequest input)
    {
        if (input.Change > 0) rewards.IncreaseRewardQuantity(rewardId, input.Change);
        else if (input.Change < 0) rewards.DecreaseRewardQuantity(rewardId, checked(-input.Change));
        else return BadRequest(new { message = "Choose a stock change of at least one item." });
        return NoContent();
    }

    [Authorize(Policy = AdminPolicy)]
    [HttpDelete("{rewardId:guid}")]
    public IActionResult Remove(Guid rewardId)
    {
        rewards.RemoveReward(rewardId);
        return NoContent();
    }

    [Authorize(Roles = "Student")]
    [HttpPost("{rewardId:guid}/claims")]
    public IActionResult Claim(Guid rewardId) => claims.TryClaim(rewardId, CurrentStudentId) switch
    {
        RewardClaimStatus.Claimed => NoContent(),
        RewardClaimStatus.OutOfStock => Conflict(new { message = "This reward is out of stock." }),
        RewardClaimStatus.InsufficientPoints => Conflict(new { message = "You need more points to claim this reward." }),
        _ => StatusCode(503, new { message = "The confirmation email could not be sent. You still have your points." })
    };
}

public record RewardRequest(string Name, int Cost, int Quantity);
public record StockRequest(int Change);
