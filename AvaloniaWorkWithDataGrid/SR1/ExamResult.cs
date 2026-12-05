using SR1;

public class ExamResult
{
    public int Points { get; set; }
    public Grade Grade { get; set; }

    public ExamResult(int points, Grade grade)
    {
        Points = points;
        Grade = grade;
    }
}