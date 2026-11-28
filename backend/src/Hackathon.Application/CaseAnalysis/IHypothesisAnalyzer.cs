using Hackathon.Application.CaseAnalysis.Model;

namespace Hackathon.Application.CaseAnalysis;

/// <summary>One independent line of reasoning; pure logic over the case and the knowledge base, no I/O.</summary>
public interface IHypothesisAnalyzer
{
    IEnumerable<Hypothesis> Analyze(CaseContext context);
}
