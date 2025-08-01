using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Model.Journal;


public class JournalEntry
{
    public String Title { get; init; }

    public JournalTime Dates { get; init; }

    public JournalEntry(JournalTime dates, String title)
    {
        this.Dates = dates;
        this.Title = title;
    }
}

public enum JournalScope
{
    YEARS, YEAR, SEASONS, SEASON, MONTHS, MONTH, WEEKS, WEEK, DAYS, DAY
}

public interface IJournalTemporal : IComparable<IJournalTemporal>
{
    /// <summary>
    /// The canonical year of the journal date.
    /// </summary>
    public int CanonicalYear { get; init; }

    /// <summary>
    /// The canonical day of year of the journal date. Day 1 is 1st of January. 
    /// </summary>
    public int CanonicalDayOfYear { get; init; }
}

public interface IJournalDate : IJournalTemporal, IComparable<IJournalDate>, IComparable
{

    /// <summary>
    /// The day of year of the journal date.
    /// </summary>
    public int DayOfYear { get; init; }

    /// <summary>
    /// The day of month of the journal date.
    /// </summary>
    public int DayOfMonth { get; init; }

    /// <summary>
    /// The month of year of the journal date.
    /// </summary>
    public int MonthOfYear { get; init; }

    /// <summary>
    /// Is the journal time single date.
    /// </summary>
    public bool IsSingleDay
    {
        get
        {
            return true;
        }
    }


    /// <inheritdoc cref="IComparable.CompareTo(object?)"/>
    public new int CompareTo(IJournalDate other)
    {
        int result = 0;
        if (result == 0)
        {
            result = CanonicalYear.CompareTo(other.CanonicalYear);
        }
        if (result == 0)
        {
            result = DayOfYear.CompareTo(other.DayOfYear);
        }
        return result;
    }

    /// <inheritdoc cref="IComparable.CompareTo(object?)"/>
    public new int CompareTo(Object? other)
    {
        if (other == null)
        {
            return -1;
        }
        else if (ReferenceEquals(this, other))
        {
            return 0;
        }
        else if (other is IJournalDate jdate)
        {
            return this.CompareTo(jdate);
        }
        else if (other is JournalTime jtime)
        {
            if (jtime.Scope == JournalScope.DAY)
            {
                return this.CompareTo(jtime.Start);
            }
            else
            {
                int result = this.CompareTo(jtime.Start);
                if (jtime.End is not null)
                {
                    if (result <= 0)
                    {
                        return this.CompareTo(jtime.End) <= 0 ? 0 : 1;
                    }
                }
                return result;
            }
        }

        throw new ArgumentException("Invalid value to compare");
    }
}

public interface JournalTime : IComparable<JournalTime>
{
    public static int CompareDate(IJournalDate? left, IJournalDate? right)
    {
        if (left is null)
        {
            return right is null ? 0 : 1;
        }
        else if (right is null)
        {
            return -1;
        }
        else
            return left.CompareTo(right);
    }

    public bool Contains(IJournalDate? date)
    {
        return date is not null && !this.Empty && this.Start.CompareTo(date) <= 0 && this.End is not null && date.CompareTo(this.End) <= 0;
    }

    public bool Contains(JournalTime? other)
    {
        return !this.Empty && other is not null && this.Contains(other.Start) && this.Contains(other.End);
    }

    public static int Compare(JournalTime? left, IJournalDate? right)
    {
        if (left is null || left.Empty)
        {
            return right is null ? 0 : 1;
        }
        else if (right is null)
        {
            return 1;
        }
        else
        {
            return left.Contains(right) ? 0 : left.Start.CompareTo(right);
        }
    }

    public static int Compare(JournalTime? left, JournalTime? right)
    {
        if (left is null || left.Empty)
        {
            return right is null || right.Empty ? 0 : -1;
        }
        else if (right is null || right.Empty)
        {
            return 1;
        }

        int startCmp = CompareDate(left.Start, right.Start), endCmp = CompareDate(left.End, right.End);
        if (left.Scope == right.Scope)
        {
            // The same scope. 
            return startCmp == 0 ? endCmp : startCmp;
        }
        else if (left.Scope > right.Scope)
        {
            // The left is larger scope.
            if (startCmp <= 0 && endCmp >= 0)
            {
                return 0;
            }
        }
        else
        {
            // The right is larger scope.
            if (startCmp >= 0 && endCmp <= 0)
            {
                return 0;
            }
        }
        return startCmp == 0 ? endCmp : startCmp;
    }

    /// <summary>
    /// The scope of the journal time.
    /// </summary>
    public JournalScope Scope { get; init; }

    /// <summary>
    /// The inclusive start date of the journal time.
    /// </summary>
    public IJournalDate Start { get; init; }

    /// <summary>
    /// The inclusive end time of the journal time.
    /// </summary>
    public IJournalDate? End { get; init; }

    /// <summary>
    /// Is the time empty. This means it does not contain any values. 
    /// </summary>
    public bool Empty
    {
        get
        {
            return this.End is null || this.Start.CompareTo(this.End) > 0;
        }
    }

    /// <summary>
    /// Is the journal time single date.
    /// </summary>
    public bool IsSingleDay
    {
        get
        {
            return this.End is not null && this.Start.CompareTo(this.End) == 0;
        }
    }

    /// <inheritdoc cref="IComparable.CompareTo(object?)"/>
    public new int CompareTo(JournalTime other)
    {
        return Compare(this, other);
    }
}

public class ViewOrder : IComparer<JournalTime>
{

    public int Compare(IJournalDate? x, IJournalDate? y)
    {
        if (x is null)
        {
            return y is null ? 0 : 1;
        }
        else if (y is null)
            return -1;
        else
        {
            return x.CompareTo(y);
        }
    }

    public int Compare(JournalTime? x, JournalTime? y)
    {
        if (x is null)
        {
            return y is null ? 0 : 1;
        }
        else if (y is null)
            return -1;
        else
        {
            int result = Compare(x.Start, y.Start);
            if (x.Scope == y.Scope)
            {
                // The same scope uses end dates in descending order as larger is before smaller.
                if (result == 0)
                {
                    return Compare(y.End, x.End);
                }
                else
                {
                    return result;
                }
            }
            else if (x.Scope > y.Scope)
                if (result <= 0)
                {
                    // Larger scope compared with smaller scope. 
                    int endResult = Compare(x.End, y.End);
                    if (endResult >= 0)
                    {
                        // x contains y. 
                        result = 0;
                    }
                }
                else
                {
                    // Smaller scope compared with larger scope.
                    int endResult = Compare(x.End, y.End);
                    if (result <= 0 && endResult >= 0)
                    {
                        result = 0;
                    }
                }
            return result;
        }
    }
}

public class ExecutionOrder : IComparer<JournalTime>
{
    public int Compare(JournalTime? x, JournalTime? y)
    {

        throw new NotImplementedException();
    }
}


/// <summary>
/// The base class of a journal.
/// </summary>
public class Journal
{

    public static IComparer<JournalTime> DefaultViewOrder { get; } = new ViewOrder();

    public static IComparer<JournalTime> DefaultExecutionOroder { get; } = new ExecutionOrder();

    IComparer<JournalTime> ViewOrder { get; init; }

    IComparer<JournalTime> ExecutionOrder { get; init; }

    Collection<JournalEntry> Entries { get; init; } = [];

    public Journal(IComparer<JournalTime> historyOrder, IComparer<JournalTime> executionOrder)
    {
        this.ViewOrder = historyOrder;
        this.ExecutionOrder = executionOrder;
    }


    public Journal() : this(new ViewOrder(), new ExecutionOrder())
    {

    }


    public Journal(Collection<JournalEntry> entries) : this()
    {
        foreach (var entry in entries)
        {
            this.Entries.Add(entry);
        }
    }

    /// <summary>
    /// Search the location of a value.
    /// </summary>
    /// <param name="entries">The list of items.</param>
    /// <param name="seeked">The seeked value.</param>
    /// <param name="start">The start of the search area.</param>
    /// <param name="end">The end of the search area.</param>
    /// <param name="comparer">The comparison function.</param>
    /// <param name="insert">Do we seek order preserving insertion index.</param>
    /// <returns>The index containing the item as a non-negative value, or -1 - insertionIndex.</returns>
    public static int BinarySearch(Collection<JournalEntry> entries, JournalEntry seeked, int start = 0, int? end = null,
    IComparer<JournalTime>? comparer = null, bool insert = false)
    {
        int s = start, lastI = end ?? entries.Count, e = lastI;
        IComparer<JournalTime> compare = comparer ?? new ViewOrder();
        while (s < e)
        {
            int i = (s + e) / 2;
            JournalEntry current = entries[i];
            int order = compare.Compare(current.Dates, seeked.Dates);
            if (order == 0)
            {
                if (insert)
                {
                    i++;
                    while (i < lastI && compare.Compare(entries[i].Dates, seeked.Dates) == 0)
                    {
                        i++;
                    }
                }
                else
                {
                    while (i < lastI - 1 && compare.Compare(entries[i + 1].Dates, seeked.Dates) == 0)
                    {
                        i++;
                    }
                }
                return i;
            }


            if (order < 0)
            {
                s = i + 1;
            }
            else
            {
                e = i;
            }
        }
        return -1 - s;
    }

    public void Add(JournalEntry entry)
    {
        int index = BinarySearch(this.Entries, entry);
        if (index >= 0)
        {
            // The entry exists.
            int s = index, e = index;
            while (s > 0 && entry.Dates.CompareTo(this.Entries[s].Dates) == 0)
            {
                if (entry.Equals(this.Entries[s]))
                {
                    throw new ArgumentException("Entry already exists");
                }
                s--;
            }
            while (e < this.Entries.Count && entry.Dates.CompareTo(this.Entries[e].Dates) == 0)
            {
                if (entry.Equals(this.Entries[e]))
                {
                    throw new ArgumentException("Entry already exists");
                }
                e++;
            }
            this.Entries.Insert(e, entry);
        }
        else
        {
            this.Entries.Insert(-1 - index, entry);
        }
    }
}
