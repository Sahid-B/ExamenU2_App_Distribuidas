using System;
using System.Collections.Generic;

namespace NetflixApp.Models;

public partial class ViewSummary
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
    /// The number of cumulative weeks in top 10 list
    /// </summary>
    public int? CumulativeWeeksInTop10 { get; set; }

    /// <summary>
    /// The duration of the period this summary refers to
    /// </summary>
    public string Duration { get; set; } = null!;

    /// <summary>
    /// The last day of the period this summary refers to
    /// </summary>
    public DateOnly EndDate { get; set; }

    /// <summary>
    /// The total hours viewed during this period
    /// </summary>
    public int HoursViewed { get; set; }

    /// <summary>
    /// The first day of the period this summary refers to
    /// </summary>
    public DateOnly StartDate { get; set; }

    /// <summary>
    /// The rank during this period
    /// </summary>
    public int? ViewRank { get; set; }

    /// <summary>
    /// The number of views during this period
    /// </summary>
    public int? Views { get; set; }

    /// <summary>
    /// The movie for this weekly summary
    /// </summary>
    public long? MovieId { get; set; }

    /// <summary>
    /// The season for this weekly summary
    /// </summary>
    public long? SeasonId { get; set; }

    public virtual Movie? Movie { get; set; }

    public virtual Season? Season { get; set; }
}
