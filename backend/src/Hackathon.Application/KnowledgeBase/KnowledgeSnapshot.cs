using Hackathon.Domain.KnowledgeBase;

namespace Hackathon.Application.KnowledgeBase;

/// <summary>An in-memory slice of the knowledge base for one analysis, indexed for fast lookups by drug and term.</summary>
public sealed class KnowledgeSnapshot
{
    private readonly Dictionary<string, Drug> _drugs;
    private readonly Dictionary<string, string> _termByCui;
    private readonly ILookup<string, DrugEffect> _effectsByDrug;
    private readonly ILookup<string, string> _indicationTermsByDrug;
    private readonly Dictionary<(string, string), InteractionLevel> _interactions;

    public KnowledgeSnapshot(
        IEnumerable<Drug> drugs,
        IEnumerable<AdverseEffect> effects,
        IEnumerable<DrugEffect> drugEffects,
        IEnumerable<DrugIndication> indications,
        IEnumerable<DrugInteraction> interactions,
        IReadOnlyList<Toxidrome> toxidromes,
        IReadOnlyList<UnreportedSubstance> unreportedSubstances)
    {
        _drugs = drugs.ToDictionary(d => d.Id);
        _termByCui = effects.ToDictionary(e => e.Cui, e => e.Name);
        _effectsByDrug = drugEffects.ToLookup(e => e.DrugId);
        _indicationTermsByDrug = indications.ToLookup(i => i.DrugId, i => TermName(i.EffectCui));
        _interactions = interactions.ToDictionary(i => (i.DrugAId, i.DrugBId), i => i.Level);
        Toxidromes = toxidromes;
        UnreportedSubstances = unreportedSubstances;
    }

    public IReadOnlyList<Toxidrome> Toxidromes { get; }
    public IReadOnlyList<UnreportedSubstance> UnreportedSubstances { get; }

    public Drug? FindDrug(string drugId) => _drugs.GetValueOrDefault(drugId);

    public string DrugName(string drugId) => FindDrug(drugId)?.Name ?? drugId;

    /// <summary>Returns the label entry when <paramref name="term"/> is a known side effect of the drug, otherwise null.</summary>
    public DrugEffect? FindSideEffect(string drugId, string term) =>
        _effectsByDrug[drugId].FirstOrDefault(e => string.Equals(TermName(e.EffectCui), term, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<string> IndicationTerms(string drugId) => _indicationTermsByDrug[drugId];

    /// <summary>False for herbs, foods and other substances that have no drug label data at all.</summary>
    public bool HasLabelData(string drugId) => _effectsByDrug[drugId].Any();

    public InteractionLevel? FindInteraction(string drugId, string otherDrugId)
    {
        var key = string.CompareOrdinal(drugId, otherDrugId) < 0 ? (drugId, otherDrugId) : (otherDrugId, drugId);
        return _interactions.TryGetValue(key, out var level) ? level : null;
    }

    public string? FindCui(string term) =>
        _termByCui.FirstOrDefault(pair => string.Equals(pair.Value, term, StringComparison.OrdinalIgnoreCase)).Key;

    private string TermName(string cui) => _termByCui.GetValueOrDefault(cui, cui);
}
