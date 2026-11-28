using Hackathon.Application.Cases;
using Hackathon.Application.KnowledgeBase;
using Hackathon.Domain.Cases;

namespace Hackathon.UnitTests.Cases;

public class CustomCaseServiceTests
{
    private readonly InMemoryCaseRepository _repository = new();
    private readonly FixedKnowledgeBase _knowledgeBase = new(drugIds: ["amlodipine"], terms: ["Oedema peripheral"]);

    private CustomCaseService Service => new(_repository, _knowledgeBase);

    [Fact]
    public async Task Create_StoresTheScenarioAsACustomCase()
    {
        var result = await Service.CreateAsync(ScenarioRequests.Valid(), CancellationToken.None);

        var stored = Assert.Single(_repository.Cases);
        Assert.NotNull(result.Case);
        Assert.StartsWith(CustomCaseService.IdPrefix, stored.Id);
        Assert.Equal(CaseOrigin.Custom, stored.Origin);
        Assert.True(result.Case.IsCustom);
    }

    [Fact]
    public async Task Create_TrimsTheText()
    {
        var result = await Service.CreateAsync(ScenarioRequests.Valid(), CancellationToken.None);

        Assert.Equal("Swollen ankles in a 78-year-old woman", result.Case?.Title);
    }

    [Fact]
    public async Task Create_RejectsDrugsThatAreNotInTheKnowledgeBase()
    {
        var valid = ScenarioRequests.Valid();
        var unknown = valid.Medications[0] with { DrugId = "made-up-drug" };

        var result = await Service.CreateAsync(valid with { Medications = [unknown] }, CancellationToken.None);

        Assert.Null(result.Case);
        Assert.Contains("medications[0].drugId", result.Errors.Keys);
        Assert.Empty(_repository.Cases);
    }

    [Fact]
    public async Task Create_MatchesTermsCaseInsensitively()
    {
        var valid = ScenarioRequests.Valid();
        var lowerCase = valid.Events[0] with { Term = "oedema peripheral" };

        var result = await Service.CreateAsync(valid with { Events = [lowerCase] }, CancellationToken.None);

        Assert.NotNull(result.Case);
    }

    [Fact]
    public async Task Create_RejectsUnknownTerms()
    {
        var valid = ScenarioRequests.Valid();
        var unknown = valid.Events[0] with { Term = "Not a real term" };

        var result = await Service.CreateAsync(valid with { Events = [unknown] }, CancellationToken.None);

        Assert.Contains("events[0].term", result.Errors.Keys);
    }

    [Fact]
    public async Task Delete_RemovesACustomCase()
    {
        var created = await Service.CreateAsync(ScenarioRequests.Valid(), CancellationToken.None);

        var result = await Service.DeleteAsync(created.Case!.Id, CancellationToken.None);

        Assert.Equal(CaseDeletionResult.Deleted, result);
        Assert.Empty(_repository.Cases);
    }

    [Fact]
    public async Task Delete_RefusesDemoCases()
    {
        await _repository.AddAsync(new PatientCase { Id = "demo", Title = "Demo", Age = 70, Sex = "male", ChiefComplaint = "x" }, CancellationToken.None);

        var result = await Service.DeleteAsync("demo", CancellationToken.None);

        Assert.Equal(CaseDeletionResult.NotCustom, result);
        Assert.Single(_repository.Cases);
    }

    [Fact]
    public async Task Delete_ReportsAMissingCase()
    {
        Assert.Equal(CaseDeletionResult.NotFound, await Service.DeleteAsync("missing", CancellationToken.None));
    }

    private sealed class InMemoryCaseRepository : ICaseRepository
    {
        public List<PatientCase> Cases { get; } = [];

        public Task<IReadOnlyList<PatientCase>> ListAsync(IReadOnlyCollection<string> customCaseIds, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<PatientCase>>(Cases.Where(c => !c.IsCustom || customCaseIds.Contains(c.Id)).ToList());

        public Task<PatientCase?> FindAsync(string id, CancellationToken cancellationToken) =>
            Task.FromResult(Cases.FirstOrDefault(c => c.Id == id));

        public Task AddAsync(PatientCase patientCase, CancellationToken cancellationToken)
        {
            Cases.Add(patientCase);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(string id, CancellationToken cancellationToken)
        {
            Cases.RemoveAll(c => c.Id == id);
            return Task.CompletedTask;
        }
    }

    private sealed class FixedKnowledgeBase(string[] drugIds, string[] terms) : IKnowledgeBaseSearch
    {
        public Task<IReadOnlyList<DrugSearchResult>> SearchDrugsAsync(string text, int limit, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<string>> SearchTermsAsync(string text, int limit, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<IReadOnlySet<string>> FindExistingDrugIdsAsync(IReadOnlyCollection<string> requested, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlySet<string>>(requested.Intersect(drugIds).ToHashSet());

        public Task<IReadOnlySet<string>> FindExistingTermsAsync(IReadOnlyCollection<string> requested, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlySet<string>>(requested.Intersect(terms, StringComparer.OrdinalIgnoreCase).ToHashSet(StringComparer.OrdinalIgnoreCase));
    }
}
