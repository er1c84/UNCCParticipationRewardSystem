using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Facilitates CRUD operations on a collection of Reward objects
/// </summary>
public interface IRewardService
{
    /// <summary>
    /// Adds a Reward object to the list of rewards
    /// </summary>
    /// <param name="reward">The Reward object being added to the list</param>
    /// <exception cref="ArgumentException">Thrown when the student already exists in the collection</exception>
    void AddReward(Reward reward);
    
    /// <summary>
    /// Returns a copy list of all Reward objects
    /// </summary>
    /// <returns> Returns a copy list of all Reward objects</returns>
    IReadOnlyList<Reward> GetAllRewards();

    /// <summary>
    /// Retrieves a specific Reward using a unique identifier
    /// </summary>
    /// <param name="rewardId">The unique global identifier (GUID) of the Reward.</param>
    /// <returns>The matching <see cref="Reward"/> object.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when a Reward with the given Guid is not found.</exception>
    Reward FindReward(Guid rewardId);
    
    /// <summary>
    /// Increases the Quantity of the Reward object specified by the RewardID unique identfier.
    /// </summary>
    /// <param name="rewardId">The unique globally unique identifier (GUID) of the Reward.</param>
    /// <param name="amount">amount to be added to the rewards quantity</param>
    /// <exception cref="KeyNotFoundException">Thrown when a Reward with the given Guid is not found.</exception>
    void IncreaseRewardQuantity(Guid rewardId, int amount);
    
    /// <summary>
    /// Decreases the quantity of the Reward object specified by the RewardID unique identfier.
    /// </summary>
    /// <param name="rewardId">The unique globally unique identifier (GUID) of the Reward.</param>
    /// <param name="amount">amount to be deducted from the rewards quantity</param>
    /// <exception cref="KeyNotFoundException">Thrown when a Reward with the given Guid is not found.</exception>
    void DecreaseRewardQuantity(Guid rewardId, int amount);

    /// <summary>
    /// Deletes the Reward object correlated to the RewardId from the collection
    /// </summary>
    /// <param name="rewardId">The unique globally unique identifier (GUID) of the Reward.</param>
    /// <exception cref="KeyNotFoundException">Thrown when a Reward with the given Guid is not found.</exception>
    void RemoveReward(Guid rewardId);
}