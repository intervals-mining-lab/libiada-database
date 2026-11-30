namespace Libiada.Database.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

/// <summary>
/// Contains numeric characteristics of complete sequences.
/// </summary>
[Table("full_characteristic")]
[Index("SequenceId", Name = "ix_characteristic_sequence_id")]
[Index("CharacteristicLinkId", Name = "ix_characteristic_characteristic_type_link")]
[Index("SequenceId", "CharacteristicLinkId", Name = "uk_characteristic", IsUnique = true)]
[Comment("Contains numeric characteristics of complete sequences.")]
public partial class CharacteristicValue
{
    /// <summary>
    /// Unique internal identifier.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    [Comment("Unique identifier.")]
    public long Id { get; set; }

    /// <summary>
    /// Id of the sequence for which the characteristic is calculated.
    /// </summary>
    [Column("sequence_id")]
    [Comment("Id of the sequence for which the characteristic is calculated.")]
    public long SequenceId { get; set; }

    /// <summary>
    /// Numerical value of the characteristic.
    /// </summary>
    [Column("value")]
    [Comment("Numerical value of the characteristic.")]
    public double Value { get; set; }

    /// <summary>
    /// Characteristic type id.
    /// </summary>
    [Column("characteristic_link_id")]
    [Comment("Characteristic type id.")]
    public short CharacteristicLinkId { get; set; }

    [ForeignKey(nameof(CharacteristicLinkId))]
    [DeleteBehavior(DeleteBehavior.NoAction)]
    [InverseProperty("CharacteristicValues")]
    public virtual FullCharacteristicLink FullCharacteristicLink { get; set; } = null!;

    [ForeignKey(nameof(SequenceId))]
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public virtual AbstractSequenceEntity Sequence { get; set; } = null!;
}
