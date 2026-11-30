namespace Libiada.Database.Models.CalculatorsData;

/// <summary>
/// The genes data.
/// </summary>
public record struct SubsequenceData
{
    /// <summary>
    /// The subsequence id.
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// The starts.
    /// </summary>
    public int[] Starts { get; }

    /// <summary>
    /// The lengths.
    /// </summary>
    public int[] Lengths { get; }

    /// <summary>
    /// The feature id.
    /// </summary>
    public byte FeatureId { get; }

    /// <summary>
    /// The partial flag.
    /// </summary>
    public bool Partial { get; }

    /// <summary>
    /// Subsequence remote id.
    /// </summary>
    public string? RemoteId { get; }

    /// <summary>
    /// The characteristics.
    /// </summary>
    public double[] CharacteristicsValues { get; set; }

    /// <summary>
    /// The attributes ids array.
    /// </summary>
    public int[] Attributes { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SubsequenceData"/> struct.
    /// </summary>
    /// <param name="subsequence">
    /// The subsequence.
    /// </param>
    /// <param name="characteristics">
    /// The characteristic.
    /// </param>
    /// <param name="attributes">
    /// Attributes of the given subsequence in form of dictionary.
    /// </param>
    public SubsequenceData(Subsequence subsequence, double[] characteristics, int[] attributes) : this(subsequence)
    {
        CharacteristicsValues = characteristics;
        Attributes = attributes ?? [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SubsequenceData"/> struct.
    /// </summary>
    /// <param name="subsequence">
    /// The subsequence.
    /// </param>
    public SubsequenceData(Subsequence subsequence)
    {
        Attributes = [];
        CharacteristicsValues = [];
        Id = subsequence.Id;
        FeatureId = (byte)subsequence.Feature;
        RemoteId = subsequence.RemoteId;
        Partial = subsequence.Partial;

        Position[] positions = subsequence.Positions.ToArray();

        Starts = new int[positions.Length + 1];
        Starts[0] = subsequence.Start;
        Lengths = new int[positions.Length + 1];
        Lengths[0] = subsequence.Length;
        for (int i = 0; i < positions.Length; i++)
        {
            Starts[i + 1] = positions[i].Start;
            Lengths[i + 1] = positions[i].Length;
        }
    }
}
