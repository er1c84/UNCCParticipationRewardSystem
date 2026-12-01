using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class RewardClaimCoordinator
{
    private readonly IRewardService _rewardService;
    private readonly IStudentService _studentService;
    private readonly RewardFulfiller _rewardFulfiller;

    public RewardClaimCoordinator(IRewardService rewardService, IStudentService studentService, RewardFulfiller rewardFulfiller)
    {
        _rewardService = rewardService;
        _studentService = studentService;
        _rewardFulfiller = rewardFulfiller;
    }

    public bool ClaimReward(Guid rewardId, int studentId) =>
        TryClaim(rewardId, studentId) == RewardClaimStatus.Claimed;

    public RewardClaimStatus TryClaim(Guid rewardId, int studentId)
    {
        Reward reward = _rewardService.FindReward(rewardId);
        Student student = _studentService.FindStudent(studentId);

        if (reward.Quantity <= 0)
        {
            return RewardClaimStatus.OutOfStock;
        }
        if (reward.Cost > student.Points)
        {
            return RewardClaimStatus.InsufficientPoints;
        }
        
        //fufill reward
        if (!_rewardFulfiller.FufillReward(student, reward))
        {
            return RewardClaimStatus.EmailFailed;
        }
        
        //reward claimed
        _rewardService.DecreaseRewardQuantity(rewardId, 1);
        _studentService.UpdateStudentPoints(studentId, 0 - reward.Cost);

        return RewardClaimStatus.Claimed;
    }
}

public enum RewardClaimStatus { Claimed, OutOfStock, InsufficientPoints, EmailFailed }
