using Hackathon.Application.Cases;
using Hackathon.Domain.Cases;

namespace Hackathon.UnitTests.Cases;

public class CreateCaseValidatorTests
{
    [Fact]
    public void Validate_AcceptsACompleteScenario()
    {
        Assert.Empty(CreateCaseValidator.Validate(ScenarioRequests.Valid()));
    }

    [Fact]
    public void Validate_RequiresTitleComplaintAndKnownSex()
    {
        var request = ScenarioRequests.Valid() with { Title = " ", ChiefComplaint = "", Sex = "unknown" };

        var errors = CreateCaseValidator.Validate(request);

        Assert.Contains("title", errors.Keys);
        Assert.Contains("chiefComplaint", errors.Keys);
        Assert.Contains("sex", errors.Keys);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(CreateCaseValidator.MaxAge + 1)]
    public void Validate_RejectsAgeOutsideTheRange(int age)
    {
        var errors = CreateCaseValidator.Validate(ScenarioRequests.Valid() with { Age = age });

        Assert.Contains("age", errors.Keys);
    }

    [Fact]
    public void Validate_RequiresAtLeastOneMedication()
    {
        var errors = CreateCaseValidator.Validate(ScenarioRequests.Valid() with { Medications = [] });

        Assert.Contains("medications", errors.Keys);
    }

    [Fact]
    public void Validate_RejectsAMedicationThatEndsBeforeItStarts()
    {
        var valid = ScenarioRequests.Valid();
        var medication = valid.Medications[0] with { End = valid.Medications[0].Start.AddDays(-1) };

        var errors = CreateCaseValidator.Validate(valid with { Medications = [medication] });

        Assert.Contains("medications[0].end", errors.Keys);
    }

    [Fact]
    public void Validate_RequiresAFindingWithATerm()
    {
        var valid = ScenarioRequests.Valid();
        var withoutTerm = valid.Events[0] with { Term = null };

        var errors = CreateCaseValidator.Validate(valid with { Events = [withoutTerm] });

        Assert.Contains("events", errors.Keys);
    }

    [Fact]
    public void Validate_DoesNotCountADiagnosisAsAFinding()
    {
        var valid = ScenarioRequests.Valid();
        var diagnosis = valid.Events[0] with { Type = ClinicalEventType.Diagnosis };

        var errors = CreateCaseValidator.Validate(valid with { Events = [diagnosis] });

        Assert.Contains("events", errors.Keys);
    }

    [Fact]
    public void Validate_RejectsALabWithLowerLimitAboveUpperLimit()
    {
        var lab = new LabResult { Date = new DateOnly(2026, 2, 1), Name = "Potassium", Value = 3, Unit = "mmol/L", ReferenceLow = 5.1m, ReferenceHigh = 3.5m };

        var errors = CreateCaseValidator.Validate(ScenarioRequests.Valid() with { Labs = [lab] });

        Assert.Contains("labs[0].referenceLow", errors.Keys);
    }

    [Fact]
    public void Validate_TreatsMissingListsAsEmpty()
    {
        var errors = CreateCaseValidator.Validate(ScenarioRequests.Valid() with { Medications = null!, Events = null! });

        Assert.Contains("medications", errors.Keys);
        Assert.Contains("events", errors.Keys);
    }
}
