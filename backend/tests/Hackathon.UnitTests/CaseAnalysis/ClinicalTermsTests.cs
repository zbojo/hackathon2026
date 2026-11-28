using Hackathon.Application.KnowledgeBase;

namespace Hackathon.UnitTests.CaseAnalysis;

public class ClinicalTermsTests
{
    [Theory]
    [InlineData("Oedema", "Oedema peripheral", true)]
    [InlineData("tachycardia", "Tachycardia", true)]
    [InlineData("Hypokalaemia", "Hyperkalaemia", false)]
    [InlineData("Oedema peripheral", "Pulmonary oedema", false)]
    public void Match_TreatsSpecificFormsAsTheSameCondition(string first, string second, bool expected) =>
        Assert.Equal(expected, ClinicalTerms.Match(first, second));
}
