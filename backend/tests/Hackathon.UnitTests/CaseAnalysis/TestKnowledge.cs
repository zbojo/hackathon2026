using Hackathon.Application.KnowledgeBase;
using Hackathon.Domain.KnowledgeBase;

namespace Hackathon.UnitTests.CaseAnalysis;

/// <summary>Builds a small in-memory knowledge base; effect terms double as their CUIs.</summary>
internal sealed class TestKnowledge
{
    private readonly List<Drug> _drugs = [];
    private readonly HashSet<string> _terms = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<DrugEffect> _effects = [];
    private readonly List<DrugIndication> _indications = [];
    private readonly List<DrugInteraction> _interactions = [];
    private readonly List<Toxidrome> _toxidromes = [];
    private readonly List<UnreportedSubstance> _substances = [];

    public TestKnowledge Drug(string id, int anticholinergicBurden = 0, params string[] atcCodes)
    {
        _drugs.Add(new Drug { Id = id, Name = id, AtcCodes = atcCodes, AnticholinergicBurden = anticholinergicBurden });
        return this;
    }

    public TestKnowledge SideEffect(string drugId, string term, double? frequency = null)
    {
        _terms.Add(term);
        _effects.Add(new DrugEffect { DrugId = drugId, EffectCui = term, Frequency = frequency });
        return this;
    }

    public TestKnowledge Indication(string drugId, string term)
    {
        _terms.Add(term);
        _indications.Add(new DrugIndication { DrugId = drugId, EffectCui = term });
        return this;
    }

    public TestKnowledge Interaction(string first, string second, InteractionLevel level)
    {
        var (a, b) = string.CompareOrdinal(first, second) < 0 ? (first, second) : (second, first);
        _interactions.Add(new DrugInteraction { DrugAId = a, DrugBId = b, Level = level });
        return this;
    }

    public TestKnowledge Toxidrome(string id, int minMatches, params string[] symptoms)
    {
        _toxidromes.Add(new Toxidrome { Id = id, Name = id, SymptomNames = symptoms, MinMatches = minMatches, Reference = "test" });
        return this;
    }

    public TestKnowledge UnreportedSubstance(string substanceId, string toxidromeId, string? requiresDrugClass = null)
    {
        _substances.Add(new UnreportedSubstance
        {
            SubstanceId = substanceId,
            DisplayName = substanceId,
            ToxidromeId = toxidromeId,
            RequiresDrugClass = requiresDrugClass,
            Mechanism = "test mechanism",
            Question = $"Do you take {substanceId}?",
            Reference = "test",
        });
        return this;
    }

    public KnowledgeSnapshot Build() => new(
        _drugs,
        _terms.Select(t => new AdverseEffect { Cui = t, Name = t }),
        _effects,
        _indications,
        _interactions,
        _toxidromes,
        _substances);
}
