using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class RewardService : IRewardService
{
    private readonly List<Reward> _rewards;

    public RewardService()
    {
        _rewards = new List<Reward>();
    }
    public void AddReward(Reward reward)
    {
        if (reward == null)
        {
            throw new ArgumentNullException(nameof(reward));
        }

        foreach (Reward re in _rewards)
        {
            if (re.RewardID == reward.RewardID)
            {
                throw new ArgumentException(
                    "A reward with this ID already exists.");
            }
        }
        _rewards.Add(reward);
    }
    
    public void RemoveReward(Guid rewardId)
    {
        Reward reward = FindReward(rewardId);
        
        _rewards.Remove(reward);
    }

    public void IncreaseRewardQuantity(Guid rewardId, int amount)
    {
        Reward reward = FindReward(rewardId);
        if (amount <= 0)
        {
            throw new ArgumentException("amount must be positive");
        }
        reward.Quantity = checked(reward.Quantity + amount);
    }
    
    public void DecreaseRewardQuantity(Guid rewardId, int amount)
    {
        Reward reward = FindReward(rewardId);
        if (amount <= 0)
        {
            throw new ArgumentException("amount must be positive");
        }
        reward.updateQuantity(amount);
    }

    public Reward FindReward(Guid rewardId)
    {
        foreach (Reward re in _rewards)
        {
            if (re.RewardID == rewardId)
            {
                return re;
            }
        }

        throw new KeyNotFoundException(
            "Reward was not found.");
    }

    public IReadOnlyList<Reward> GetAllRewards()
    {
        IReadOnlyList<Reward> rewards = _rewards;
        return rewards;
    }
}
