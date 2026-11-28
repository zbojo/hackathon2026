namespace Hackathon.Application.KnowledgeBase;

public interface IKnowledgeBaseReader
{
    /// <summary>Loads everything the analysis needs about the given drugs plus all toxidromes and unreported substances.</summary>
    Task<KnowledgeSnapshot> LoadAsync(IReadOnlyCollection<string> drugIds, CancellationToken cancellationToken);
}
