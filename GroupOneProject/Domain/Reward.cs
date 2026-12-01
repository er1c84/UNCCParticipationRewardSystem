namespace GroupOneProject.Domain;

/// <summary>
/// Represents a reward in the campus achievement system.
/// </summary>
public class Reward
{
    public Guid RewardID { get; }
    public string RewardName { get; }
    public int Cost { get; }
    public int Quantity { get; set; }

    public Reward(Guid rewardId, string rewardName, int cost, int quantity)
    {
        if (rewardId == Guid.Empty)
        {
            throw new ArgumentException("A reward identifier is required.", nameof(rewardId));
        }
        if (string.IsNullOrWhiteSpace(rewardName))
        {
            throw new ArgumentNullException(nameof(rewardName));
        }
        if (cost <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cost), "A reward must cost at least one point.");
        }
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Starting stock must be at least one.");
        }
        
        RewardID = rewardId;
        RewardName = rewardName;
        Cost = cost;
        Quantity = quantity;
    }

    public void updateQuantity(int amount)
    {
        if (Quantity < amount)
        {
            throw new ArgumentException("The reward does not have the required quantity.");
        }
        Quantity -= amount;
    }
}
