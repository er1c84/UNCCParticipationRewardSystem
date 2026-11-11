using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class RewardClaimCoordinator
{
    private IRewardService _rewardService;
    private IStudentService _studentService;
    private RewardFulfiller _rewardFulfiller;

    public RewardClaimCoordinator(IRewardService rewardService, IStudentService studentService, RewardFulfiller rewardFulfiller)
    {
        _rewardService = rewardService;
        _studentService = studentService;
        _rewardFulfiller = rewardFulfiller;
    }

    public bool ClaimReward(Guid rewardId, int studentId)
    {
        Reward reward = _rewardService.FindReward(rewardId);
        Student student = _studentService.FindStudent(studentId);

        if (reward.Quantity <= 0)
        {
            Console.Write("Reward is not in stock.");
            return false;
        }
        if (reward.Cost > student.Points)
        {
            Console.Write("Student does not have enough points to claim this reward.");
            return false;
        }
        
        //fufill reward
        if (!_rewardFulfiller.FufillReward(student, reward))
        {
            Console.WriteLine("Error: Reward could not be fulfilled.");
            return false;
        }
        
        //reward claimed
        _rewardService.DecreaseRewardQuantity(rewardId, 1);
        _studentService.UpdateStudentPoints(studentId, 0 - reward.Cost);

        return true;
    }
}