using System;
using System.Collections.Generic;

namespace NetflixApp.Models;

public partial class Movie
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
    /// A flag that indicates if this title is available outside US
    /// </summary>
    public bool? AvailableGlobally { get; set; }

    /// <summary>
    /// The original language/region of the movie
    /// </summary>
    public string? Locale { get; set; }

    /// <summary>
    /// The movie title in its original language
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
    /// The movie title
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// Borrado logico: true cuando el registro fue eliminado
    /// </summary>
    public bool IsDeleted { get; set; }

    public virtual ICollection<ViewSummary> ViewSummaries { get; set; } = new List<ViewSummary>();
}
