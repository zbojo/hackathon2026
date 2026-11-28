using Hackathon.Domain.Cases;

namespace Hackathon.Benchmark;

/// <summary>
/// Generates synthetic patients with one injected hidden drug cause plus noise:
/// unrelated background drugs, unrelated symptoms and a misleading working diagnosis.
/// </summary>
internal sealed class CaseGenerator(SeedData seed, Random random)
{
    private const double MinimumUsefulFrequency = 0.01;
    private const string AnticholinergicToxidromeId = "anticholinergic";
    private static readonly DateOnly Day0 = new(2026, 1, 1);

    /// <summary>Widely prescribed drugs used for causes and as background medication.</summary>
    private static readonly string[] CommonDrugs =
    [
        "amlodipine", "atorvastatin", "simvastatin", "metformin", "lisinopril", "ramipril", "losartan", "hydrochlorothiazide",
        "furosemide", "metoprolol", "bisoprolol", "omeprazole", "pantoprazole", "sertraline", "citalopram", "fluoxetine",
        "paroxetine", "amitriptyline", "tramadol", "acetaminophen", "warfarin", "apixaban", "clopidogrel", "aspirin",
        "prednisone", "gabapentin", "pregabalin", "donepezil", "tamsulosin", "oxybutynin", "allopurinol", "glipizide",
        "glimepiride", "montelukast", "cetirizine", "loratadine", "quetiapine", "zolpidem", "alprazolam", "diazepam",
        "clarithromycin", "ciprofloxacin", "amoxicillin", "digoxin", "spironolactone", "verapamil", "diltiazem",
        "venlafaxine", "duloxetine", "mirtazapine", "trazodone", "promethazine", "hydroxyzine",
    ];

    private static readonly string[] NoiseSymptoms = ["Headache", "Back pain", "Fatigue", "Cough", "Insomnia", "Nausea", "Arthralgia", "Dizziness"];

    private static readonly string[] MisleadingDiagnoses =
    [
        "Viral infection", "Anxiety disorder", "Early dementia", "Heart failure exacerbation", "Age-related frailty",
        "Fibromyalgia", "Gastroenteritis", "Primary hypertension", "Depression relapse",
    ];

    private string[] AvailableDrugs => CommonDrugs.Where(seed.HasLabel).ToArray();

    public IEnumerable<BenchmarkCase> Generate(int casesPerCause)
    {
        foreach (var cause in Enum.GetValues<CauseType>())
        {
            for (var i = 0; i < casesPerCause; i++)
            {
                yield return Generate(cause, $"{cause.ToString().ToLowerInvariant()}-{i + 1:000}");
            }
        }
    }

    private BenchmarkCase Generate(CauseType cause, string id)
    {
        var draft = cause switch
        {
            CauseType.Cascade => Cascade(),
            CauseType.Interaction => Interaction(),
            CauseType.Burden => Burden(),
            CauseType.UnreportedSubstance => UnreportedSubstance(),
            _ => throw new ArgumentOutOfRangeException(nameof(cause)),
        };

        AddNoise(draft);
        var patientCase = new PatientCase
        {
            Id = id,
            Title = id,
            Age = random.Next(55, 90),
            Sex = random.Next(2) == 0 ? "female" : "male",
            ChiefComplaint = string.Join(", ", draft.Events.Where(e => e.Type != ClinicalEventType.Prescription).Select(e => e.Description).Take(3)),
            Medications = draft.Medications,
            Events = draft.Events.OrderBy(e => e.Date).ToList(),
        };
        return new BenchmarkCase(patientCase, cause, draft.Culprits);
    }

    private sealed class Draft
    {
        public List<Medication> Medications { get; } = [];
        public List<ClinicalEvent> Events { get; } = [];
        public HashSet<string> Culprits { get; } = [];
    }

    private Draft Cascade()
    {
        var candidates = (
            from cause in AvailableDrugs
            from effect in seed.EffectsByDrug[cause]
            where effect.Frequency >= MinimumUsefulFrequency
            from treatment in AvailableDrugs
            where treatment != cause && seed.IndicationsByDrug[treatment].Contains(effect.Term, StringComparer.OrdinalIgnoreCase)
            let downstream = seed.EffectsByDrug[treatment]
                .Where(e => e.Frequency >= MinimumUsefulFrequency && !string.Equals(e.Term, effect.Term, StringComparison.OrdinalIgnoreCase))
                .Select(e => e.Term)
                .ToList()
            where downstream.Count > 0
            select (Cause: cause, Trigger: effect.Term, Treatment: treatment, Downstream: downstream)).ToList();

        var (causeDrug, trigger, treatmentDrug, downstreamTerms) = Pick(candidates);
        var triggerDay = random.Next(20, 40);
        var treatmentDay = triggerDay + random.Next(2, 8);

        var draft = new Draft();
        draft.Medications.Add(Medication(causeDrug, 0));
        draft.Events.Add(Finding(trigger, triggerDay));
        draft.Medications.Add(Medication(treatmentDrug, treatmentDay));
        draft.Events.Add(Prescription(treatmentDrug, treatmentDay));
        draft.Events.Add(Finding(Pick(downstreamTerms), treatmentDay + random.Next(10, 30)));
        draft.Culprits.UnionWith([causeDrug, treatmentDrug]);
        return draft;
    }

    private Draft Interaction()
    {
        var drugs = AvailableDrugs;
        var pairs = (
            from a in drugs
            from b in drugs
            where string.CompareOrdinal(a, b) < 0 && seed.IsMajorInteraction(a, b)
            select (a, b)).ToList();
        var (first, second) = Pick(pairs);

        var effects = seed.EffectsByDrug[first].Concat(seed.EffectsByDrug[second])
            .Where(e => e.Frequency >= MinimumUsefulFrequency)
            .Select(e => e.Term)
            .Distinct()
            .ToList();
        var secondStart = random.Next(60, 120);

        var draft = new Draft();
        draft.Medications.Add(Medication(first, 0));
        draft.Medications.Add(Medication(second, secondStart));
        foreach (var term in PickMany(effects, 2))
        {
            draft.Events.Add(Finding(term, secondStart + random.Next(3, 15)));
        }

        draft.Culprits.UnionWith([first, second]);
        return draft;
    }

    private Draft Burden()
    {
        var anticholinergics = AvailableDrugs.Where(d => seed.AnticholinergicBurden.GetValueOrDefault(d) > 0).ToList();
        List<string> chosen;
        do
        {
            chosen = PickMany(anticholinergics, random.Next(2, 4));
        }
        while (chosen.Sum(d => seed.AnticholinergicBurden[d]) < 3);

        var toxidrome = seed.Toxidromes.Single(t => t.Id == AnticholinergicToxidromeId);
        var onset = random.Next(30, 90);

        var draft = new Draft();
        foreach (var drug in chosen)
        {
            draft.Medications.Add(Medication(drug, random.Next(0, onset - 5)));
        }

        foreach (var term in PickMany(toxidrome.Symptoms, random.Next(2, 4)))
        {
            draft.Events.Add(Finding(term, onset + random.Next(0, 10)));
        }

        draft.Culprits.UnionWith(chosen);
        return draft;
    }

    private Draft UnreportedSubstance()
    {
        var substance = Pick(seed.Substances);
        var toxidrome = seed.Toxidromes.Single(t => t.Id == substance.ToxidromeId);
        var hiddenStart = random.Next(30, 90);

        var draft = new Draft();
        if (substance.RequiresDrugClass is { } atcClass)
        {
            var partners = seed.AtcCodes.Where(p => p.Value.Any(c => c.StartsWith(atcClass)) && seed.HasLabel(p.Key)).Select(p => p.Key).ToList();
            draft.Medications.Add(Medication(Pick(partners), -random.Next(100, 700)));
        }

        draft.Medications.Add(Medication(substance.Id, hiddenStart) with { ReportedByPatient = false });
        foreach (var term in PickMany(toxidrome.Symptoms, Math.Max(toxidrome.MinMatches, 3)))
        {
            draft.Events.Add(Finding(term, hiddenStart + random.Next(2, 10)));
        }

        draft.Culprits.Add(substance.Id);
        return draft;
    }

    private void AddNoise(Draft draft)
    {
        var used = draft.Medications.Select(m => m.DrugId).ToHashSet();
        foreach (var drug in PickMany(AvailableDrugs.Where(d => !used.Contains(d)).ToList(), random.Next(2, 4)))
        {
            draft.Medications.Add(Medication(drug, -random.Next(100, 700)));
        }

        foreach (var term in PickMany(NoiseSymptoms, random.Next(0, 3)))
        {
            draft.Events.Add(Finding(term, random.Next(0, 120)));
        }

        var lastSymptom = draft.Events.Where(e => e.Type == ClinicalEventType.Symptom).Max(e => e.Date);
        draft.Events.Add(new ClinicalEvent { Date = lastSymptom.AddDays(1), Type = ClinicalEventType.Diagnosis, Description = Pick(MisleadingDiagnoses) });
    }

    private static Medication Medication(string drugId, int startDay) => new()
    {
        DrugId = drugId,
        DisplayName = drugId,
        Start = Day0.AddDays(startDay),
    };

    private static ClinicalEvent Finding(string term, int day) => new()
    {
        Date = Day0.AddDays(day),
        Type = ClinicalEventType.Symptom,
        Description = term,
        Term = term,
    };

    private static ClinicalEvent Prescription(string drugId, int day) => new()
    {
        Date = Day0.AddDays(day),
        Type = ClinicalEventType.Prescription,
        Description = $"{drugId} prescribed",
    };

    private T Pick<T>(IReadOnlyList<T> items) =>
        items.Count == 0 ? throw new InvalidOperationException("Nothing to pick from; the seed data is missing a case type.") : items[random.Next(items.Count)];

    private List<T> PickMany<T>(IReadOnlyList<T> items, int count) =>
        items.OrderBy(_ => random.Next()).Take(count).ToList();
}
