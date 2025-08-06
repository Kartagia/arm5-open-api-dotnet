using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Model.Journal;


public class JournalEntry
{
    public String Title { get; init; }

    public IJournalDateSpan Dates { get; init; }

    public JournalEntry(IJournalDateSpan dates, String title)
    {
        this.Dates = dates;
        this.Title = title;
    }
}

public enum JournalScope
{
    YEARS, YEAR, SEASONS, SEASON, MONTHS, MONTH, WEEKS, WEEK, DAYS, DAY
}

/// <summary>
/// The basic date fields. 
/// </summary>
public enum DateField
{
    Era,
    Year,
    Season,
    Month,
    Week,
    Day
}

public class JournalField(string name, DateField field)
{
    /// <summary>
    /// The name of the journal field. 
    /// </summary>
    public string Name { get; init; } = name;

    /// <summary>
    /// The simple field of the journal field. 
    /// </summary>
    public DateField Field { get; init; } = field;
}

public class SimpleField(string name, DateField field) : JournalField(name, field)
{

    public int CompareTo(SimpleField other)
    {
        return this.Field.CompareTo(other.Field);
    }

    public int CompareTo(CompoundField other)
    {
        return -other.CompareTo(this);
    }
}

public class CompoundField : JournalField
{
    /// <summary>
    /// Check date fields.
    /// </summary>
    /// <param name="fields">The tested date fields.</param>
    /// <returns>A valid date fields.</returns>
    /// <exception cref="ArgumentException">The fields contained an invalid value, or was empty.</exception>
    public static Collection<DateField> CheckFields(Collection<DateField> fields, string message = "Invalid fields")
    {
        if (fields.Count < 1)
        {
            throw new ArgumentException(message, nameof(fields), new ArgumentOutOfRangeException(nameof(fields), "At least one field required"));
        }
        return fields.Aggregate<DateField, Collection<DateField>>([],
        (Results, field) =>
        {
            if (Results.Count > 0)
            {
                if (Results[-1].CompareTo(field) < 0)
                {
                    throw new ArgumentException(message, nameof(fields), new ArgumentException("Not in order", Results.Count.ToString()));
                }
            }
            Results.Add(field);
            return Results;
        });

    }

    /// <summary>
    /// Check simple fields.
    /// </summary>
    /// <param name="fields">The tested simple fields.</param>
    /// <returns>A valid list of simple fields.</returns>
    /// <exception cref="ArgumentException">The fields contained an invalid value, or was empty.</exception>
    public static Collection<SimpleField> CheckFields(Collection<SimpleField> fields, string message = "Invalid fields")
    {
        if (fields.Count < 1)
        {
            throw new ArgumentException(message, nameof(fields), new Exception("At least one field required"));
        }
        return fields.Aggregate<SimpleField, Collection<SimpleField>>([],
        (Results, field) =>
        {
            if (Results.Count > 0)
            {
                if (Results[-1].CompareTo(field) >= 0)
                {
                    throw new ArgumentException(message, nameof(fields), new ArgumentException("Not in order", Results.Count.ToString()));
                }
            }
            Results.Add(field);
            return Results;
        });
    }

    public Collection<SimpleField> Fields { get; init; }

    CompoundField(string name, Collection<SimpleField> fields) : base(name, CheckFields(fields)[-1].Field)
    {
        this.Fields = fields;
    }

    public int CompareTo(DateField field)
    {
        int result = this.Field.CompareTo(field);
        return result == 0 && this.Fields.Count > 0 ? -1 : result;
    }

    public int CompareTo(SimpleField other)
    {
        int result = this.Field.CompareTo(other);
        if (result == 0)
        {
            return this.Fields.Count > 1 ? 1 : -1;
        }
        else
        {
            return result;
        }
    }

    public int CompareTo(CompoundField other)
    {
        return CompareTo(other.Fields);
    }

    public int CompareTo(Collection<SimpleField> other)
    {
        int index = this.Fields.Count, otherIndex = other.Count;
        if (otherIndex == 0)
            return -1;

        int comparison = 0;
        SimpleField thisKey, otherKey;
        while (comparison == 0 && index >= 0 && otherIndex >= 0)
        {
            thisKey = this.Fields[index];
            otherKey = other[otherIndex];
            comparison = thisKey.CompareTo(otherKey);
            if (comparison == 0)
            {
                index--;
                otherIndex--;
            }
        }
        if (comparison == 0)
        {
            if (index >= 0)
            {
                /// The current has smaller scope 
                return 1;
            }
            else if (otherIndex >= 0)
            {
                /// The other has smaller scope.
                return -1;
            }
        }
        return comparison;
    }
}

/// <summary>
/// Structure storing jounral date.
/// </summary>
/// <param name="year">The canonical year.</param>
/// <param name="dayOfYear">The canonical day of year.</param>
public struct JournalDateStruct(int year, int dayOfYear)
{
    public int CanonicalYear = year;

    public int CanonicalDayOfYear = dayOfYear;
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

    /// <summary>
    /// Convert journal temporal to date structure.
    /// </summary>
    /// <returns>The journal date structure of the current journal temporal.</returns>
    public JournalDateStruct ToJournalDateStruct()
    {
        return new JournalDateStruct(this.CanonicalYear, this.CanonicalDayOfYear);
    }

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
        else if (other is IJournalDateSpan jtime)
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

public interface IJournalDateSpan : IComparable<IJournalDateSpan>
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

    public bool Contains(IJournalDateSpan? other)
    {
        return !this.Empty && other is not null && this.Contains(other.Start) && this.Contains(other.End);
    }

    public static int Compare(IJournalDateSpan? left, IJournalDate? right)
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

    public static int Compare(IJournalDateSpan? left, IJournalDateSpan? right)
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
    public new int CompareTo(IJournalDateSpan other)
    {
        return Compare(this, other);
    }
}

public class ViewOrder : IComparer<IJournalDateSpan>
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

    public int Compare(IJournalDateSpan? x, IJournalDateSpan? y)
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

public class ExecutionOrder : IComparer<IJournalDateSpan>
{
    public int Compare(IJournalDateSpan? x, IJournalDateSpan? y)
    {

        throw new NotImplementedException();
    }
}


/// <summary>
/// The base class of a journal.
/// </summary>
public class Journal
{

    public static IComparer<IJournalDateSpan> DefaultViewOrder { get; } = new ViewOrder();

    public static IComparer<IJournalDateSpan> DefaultExecutionOroder { get; } = new ExecutionOrder();

    IComparer<IJournalDateSpan> ViewOrder { get; init; }

    IComparer<IJournalDateSpan> ExecutionOrder { get; init; }

    Collection<JournalEntry> Entries { get; init; } = [];

    public Journal(IComparer<IJournalDateSpan> historyOrder, IComparer<IJournalDateSpan> executionOrder)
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
    IComparer<IJournalDateSpan>? comparer = null, bool insert = false)
    {
        int s = start, lastI = end ?? entries.Count, e = lastI;
        IComparer<IJournalDateSpan> compare = comparer ?? new ViewOrder();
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
