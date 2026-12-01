using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class RewardFulfiller
{
    private EmailService _emailService;
    
    public RewardFulfiller(EmailService emailService)
    {
        _emailService = emailService;
    }

    public bool FufillReward(Student student, Reward reward)
    {
        string subject = "UNCC Achievement System : You've claimed a reward!";
        string body = buildEmail(student, reward);
        return _emailService.SendEmail(student.Email, subject, body);
    }

    private string buildEmail(Student student, Reward reward)
    {
        return "Hello " + student.Name + ",\n\nYou have claimed the " + reward.RewardName + " reward!\n\n[Insert claiming details here]\n\nThank you for using the UNCC Student Achievement System!";
    }
}