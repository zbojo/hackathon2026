using Hackathon.Application.CaseAnalysis;

namespace Hackathon.UnitTests.CaseAnalysis;

public class NaranjoAssessmentTests
{
    [Theory]
    [InlineData(true, OnsetTiming.AfterStart, false, true, 6, "probable")]
    [InlineData(true, OnsetTiming.AfterStart, true, false, 2, "possible")]
    [InlineData(false, OnsetTiming.BeforeStart, true, false, -2, "doubtful")]
    public void Score_FollowsTheNaranjoQuestions(bool labelled, OnsetTiming timing, bool otherDrugs, bool lab, int score, string category)
    {
        var assessment = NaranjoAssessment.Assess(labelled, timing, otherDrugs, lab);

        Assert.Equal(score, assessment.Score);
        Assert.Equal(category, assessment.Category);
    }
}
