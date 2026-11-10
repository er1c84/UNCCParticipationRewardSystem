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
    public string EmailBody { get; }

    public Reward(Guid rewardId, string rewardName, int cost, int quantity, string emailBody)
    {
        if (rewardId == Guid.Empty)
        {
            throw new ArgumentException("A reward identifier is required.", nameof(rewardId));
        }
        if (string.IsNullOrWhiteSpace(rewardName))
        {
            throw new ArgumentNullException(nameof(rewardName));
        }
        if (string.IsNullOrWhiteSpace(emailBody))
        {
            throw new ArgumentNullException(nameof(emailBody));
        }
        if (cost <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cost) + "must be >= 0");
        }
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity) + "must be >= 0");
        }
        
        RewardID = rewardId;
        RewardName = rewardName;
        Cost = cost;
        Quantity = quantity;
        EmailBody = emailBody;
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