using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class RewardService : IRewardService
{
    private readonly List<Reward> _rewards;

    public RewardService()
    {
        _rewards = new List<Reward>();
        
        //populate with test rewards
        AddReward(new Reward(Guid.NewGuid(), "Pencil Pack", 300, 100));
        AddReward(new Reward(Guid.NewGuid(), "Pen Pack", 350, 100));
        AddReward(new Reward(Guid.NewGuid(), "Highlighter Pack", 400, 75));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Sticker Pack", 250, 150));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Lanyard", 450, 75));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Keychain", 500, 75));
        AddReward(new Reward(Guid.NewGuid(), "Spiral Notebook", 500, 100));
        AddReward(new Reward(Guid.NewGuid(), "Campus Coffee Voucher", 600, 50));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Drawstring Bag", 750, 50));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Coffee Mug", 850, 40));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Water Bottle", 1000, 40));
        AddReward(new Reward(Guid.NewGuid(), "Charlotte 49ers T-Shirt", 1250, 50));
        AddReward(new Reward(Guid.NewGuid(), "Charlotte 49ers Baseball Cap", 1500, 35));
        AddReward(new Reward(Guid.NewGuid(), "Campus Dining Voucher", 1500, 40));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Desk Mat", 1750, 25));
        AddReward(new Reward(Guid.NewGuid(), "Charlotte 49ers Beanie", 1800, 30));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Umbrella", 2000, 25));
        AddReward(new Reward(Guid.NewGuid(), "Charlotte 49ers Sweatshirt", 2500, 25));
        AddReward(new Reward(Guid.NewGuid(), "UNCC Backpack", 3500, 15));
        AddReward(new Reward(Guid.NewGuid(), "Charlotte 49ers Hoodie", 4000, 20));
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
