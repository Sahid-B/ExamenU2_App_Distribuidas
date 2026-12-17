using System;
using System.Collections.Generic;

namespace NetflixApp.Models;

public partial class Season
{
    /// <summary>
    /// Primary unique identifier
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Date when this record was created
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Date when this record was last modified
    /// </summary>
    public DateTime ModifiedDate { get; set; }

    /// <summary>
    /// The season title in its original language
    /// </summary>
    public string? OriginalTitle { get; set; }

    /// <summary>
    /// Date when this title was released
    /// </summary>
    public DateOnly? ReleaseDate { get; set; }

    /// <summary>
    /// The total runtime in minutes
    /// </summary>
    public long? Runtime { get; set; }

    /// <summary>
    /// The season number
    /// </summary>
    public int? SeasonNumber { get; set; }

    /// <summary>
    /// The season title
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// The TV show that this season belongs to
    /// </summary>
    public long? TvShowId { get; set; }

    /// <summary>
    /// Borrado logico: true cuando el registro fue eliminado
    /// </summary>
    public bool IsDeleted { get; set; }

    public virtual TvShow? TvShow { get; set; }

    public virtual ICollection<ViewSummary> ViewSummaries { get; set; } = new List<ViewSummary>();
}
