using EventEase.Models;

namespace EventEase.Data;

/// <summary>
/// In-memory sample events used while EventEase has no database.
/// The same list is shared so listing, details, and registration pages
/// can look up an event by ID during the current browser session.
/// </summary>
public static class EventCatalog
{
    private static List<Event> Events = CreateSampleEvents();
    private static Dictionary<int, Event> EventsById = CreateLookup(Events);

    public static int? SyntheticCount { get; private set; }

    public static event Action? Changed;

    public static List<Event> GetEvents() => Events;

    public static void NotifyChanged() => Changed?.Invoke();

    public static Event? GetEventById(int id) =>
        EventsById.TryGetValue(id, out var eventItem) ? eventItem : null;

    public static void EnsureDataset(int? count)
    {
        if (count is > 0)
        {
            if (SyntheticCount != count)
            {
                LoadSyntheticEvents(count.Value);
            }

            return;
        }

        if (SyntheticCount is not null)
        {
            LoadSampleEvents();
        }
    }

    public static void LoadSampleEvents()
    {
        ReplaceEvents(CreateSampleEvents());
        SyntheticCount = null;
    }

    public static void LoadSyntheticEvents(int count)
    {
        if (count < 1)
        {
            LoadSampleEvents();
            return;
        }

        var startDate = new DateTime(2027, 1, 1);
        ReplaceEvents(Enumerable.Range(1, count)
            .Select(index => new Event
            {
                Id = index,
                Name = $"Synthetic Event {index}",
                Date = startDate.AddDays(index % 365),
                Location = index % 2 == 0 ? "Conference Center" : "Community Hall",
                Description = $"Synthetic event {index} used to measure listing performance."
            })
            .ToList());
        SyntheticCount = count;
    }

    private static void ReplaceEvents(List<Event> events)
    {
        Events = events;
        EventsById = CreateLookup(events);
        Changed?.Invoke();
    }

    private static Dictionary<int, Event> CreateLookup(List<Event> events) =>
        events.ToDictionary(eventItem => eventItem.Id);

    private static List<Event> CreateSampleEvents() =>
    [
        new Event
        {
            Id = 1,
            Name = "Annual Strategy Offsite",
            Date = new DateTime(2027, 3, 12),
            Location = "Chicago Headquarters",
            Description = "Leadership planning session covering yearly goals, budgets, and team priorities."
        },
        new Event
        {
            Id = 2,
            Name = "Engineering Town Hall",
            Date = new DateTime(2027, 1, 22),
            Location = "Seattle Campus Auditorium",
            Description = "Company-wide engineering update with product demos and an open Q&A."
        },
        new Event
        {
            Id = 3,
            Name = "Client Partner Dinner",
            Date = new DateTime(2027, 2, 18),
            Location = "The Langham, Boston",
            Description = "Evening reception for key client partners and account leadership."
        },
        new Event
        {
            Id = 4,
            Name = "Spring Team Picnic",
            Date = new DateTime(2027, 4, 10),
            Location = "Riverside Park Pavilion",
            Description = "Outdoor social gathering with lunch, games, and family activities."
        },
        new Event
        {
            Id = 5,
            Name = "Charity Bake Sale",
            Date = new DateTime(2027, 2, 6),
            Location = "Community Hall",
            Description = "Volunteer-run bake sale raising funds for the local food pantry."
        },
        new Event
        {
            Id = 6,
            Name = "Summer Rooftop Social",
            Date = new DateTime(2027, 7, 17),
            Location = "Harborview Terrace",
            Description = "Casual after-work social for colleagues, friends, and invited guests."
        }
    ];
}
