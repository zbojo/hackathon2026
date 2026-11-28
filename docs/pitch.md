# Pitch: Read Between The Pills (3 minutes)

Team Everybody Lies · Challenge #2 "Dr. House"

| Time | Part | On screen |
|---|---|---|
| 0:00–0:25 | Hook | Title slide |
| 0:25–1:55 | Live demo: the 78-year-old patient | Deployed app |
| 1:55–2:25 | Benchmark | Benchmark slide |
| 2:25–2:50 | How we score on the criteria | Criteria slide |
| 2:50–3:00 | Close | Title slide |

## 0:00 Hook

> A 78-year-old woman comes in with palpitations, weakness and swollen ankles. Every doctor in this room would say: heart failure, maybe a new arrhythmia. Order an echo, add another drug.
>
> She does not have heart failure. She has her medication list.
>
> Adverse drug reactions are one of the most common reasons older patients end up in hospital, and they are routinely mistaken for a new disease. House would say: everybody lies. We say: read between the pills.

## 0:25 Live demo

**1. The patient (15 s).** Open the case list, click the 78-year-old woman.

> Four drugs, a timeline, a few labs. Nothing looks wrong on its own. Note the dates: amlodipine in January, ankle swelling in February, furosemide the same day, potassium down in March.

**2. Junior's obvious diagnosis (10 s).** Click *Ask House*.

> First, Junior speaks. Junior looks only at the symptoms and says what everyone says: heart failure with a new arrhythmia, 58 % confident. We always state the obvious answer, because then we can test it.

**3. The House whiteboard (30 s).** Let the hypotheses appear one by one.

> Now House goes through every hypothesis and crosses them out, with a reason.
> Heart failure? NT-proBNP is normal and the echo is fine. Crossed out.
> Primary arrhythmia? The U waves on the ECG appear after the potassium drop. Crossed out.
> A statin interaction? Creatine kinase is normal. Crossed out.
> And the confirmed cause, circled in green: a prescribing cascade.

**4. The cascade (15 s).** Scroll to the cascade graph.

> Amlodipine causes ankle swelling. Nobody recognised it as a side effect, so it was treated as a new disease with furosemide. Furosemide drove her potassium down, and low potassium gives you palpitations and weakness. One drug, read as a disease, became the next drug.

**5. The "everybody lies" twist (10 s).** Point at the open hypothesis and the questions panel.

> But House is not finished. Low potassium with a blood pressure that stays high is also the pattern of something that is not in the record at all. The system tells the doctor what to ask: "Do you eat liquorice or drink liquorice tea?" Liquorice lowers potassium. Patients never mention it, because it is not a medicine.
>
> (Optional, if time: open the 34-year-old on sertraline. The record looks harmless, but the pattern is serotonin syndrome, and the system infers the herbal remedy she never mentioned: St John's wort.)

**6. The evidence chain (10 s).** Scroll to the evidence chain.

> Every step has a source you can check: the timeline event, the drug label in SIDER, the lab value, the Naranjo causality score. The language model never invents a drug effect or a number. It ranks and explains; the facts come from the data.

## 1:55 Benchmark

> Does it only work on our favourite case? We generated 100 synthetic patients, each with one hidden drug cause injected: cascades, interactions, cumulative burden and unreported substances, plus noise: unrelated symptoms, missing labs, misspelled drug names.

Slide: a table of top-1 and top-3 accuracy per cause type, our system next to a plain LLM baseline. Fill in the numbers from the benchmark run (task M5) on the day; do not round them up.

> A plain LLM finds the obvious disease. Our analyzers find the pill.

## 2:25 How we score on the criteria

| Criterion | What we showed |
|---|---|
| Accuracy (35 %) | Deterministic analyzers over real drug datasets, measured on a 100-patient benchmark against a plain LLM |
| Overcoming bias (25 %) | Junior states the obvious diagnosis; House tests and crosses out every hypothesis with a reason, live on the whiteboard |
| Explainability (20 %) | Evidence chain where every step names its source: SIDER, FAERS, timeline, Naranjo |
| Technical execution (20 %) | Clean Architecture .NET API, Angular, PostgreSQL, Docker, CI/CD, deployed on Azure |

## 2:50 Close

> It's never lupus. Sometimes it's the pills. Read Between The Pills is decision support for the doctor: it does not diagnose, it makes sure nobody forgets to read the medication list.

## Demo checklist

- Run the demo on the deployed Azure version, not localhost.
- Open the case list in a tab before going on stage; the analysis call takes a second.
- If time runs short, press *Show all* on the whiteboard instead of waiting for the animation.
- Say "decision support" at least once; never call it a diagnosis.
