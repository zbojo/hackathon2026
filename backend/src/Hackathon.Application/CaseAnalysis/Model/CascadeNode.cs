namespace Hackathon.Application.CaseAnalysis.Model;

/// <summary>One step of a prescribing cascade, in order: drug, the effect it caused, the drug given for it, and so on.</summary>
public sealed record CascadeNode(CascadeNodeType Type, string Label);
