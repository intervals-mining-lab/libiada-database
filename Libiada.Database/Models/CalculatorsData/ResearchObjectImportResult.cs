namespace Libiada.Database.Models.CalculatorsData;

/// <summary>
/// The research object import result.
/// </summary>
public record struct ResearchObjectImportResult
{
    /// <summary>
    /// All possible names of the research object.
    /// </summary>
    public string AllNames { get; set; }

    /// <summary>
    /// The saved name.
    /// </summary>
    public string ResearchObjectName { get; set; }

    /// <summary>
    /// The result of import.
    /// </summary>
    public string Result { get; set; }

    /// <summary>
    /// The status.
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// The sequence type.
    /// </summary>
    public string SequenceType { get; set; }

    /// <summary>
    /// The group.
    /// </summary>
    public string Group { get; set; }
}
