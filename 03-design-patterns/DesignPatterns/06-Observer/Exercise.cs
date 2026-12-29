namespace DesignPatterns.Observer;

public class LessonInbox
{
    private readonly Course course;
    private readonly List<string> messages = new();
    private bool following;

    public LessonInbox(Course course)
    {
        this.course = course;
    }

    public IReadOnlyList<string> Messages => messages;

    public void Follow()
    {
        if (following)
            return;

        course.LessonPublished += messages.Add;
        following = true;
    }

    public void Unfollow()
    {
        course.LessonPublished -= messages.Add;
        following = false;
    }
}
