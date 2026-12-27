using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Tracks local attendance for registered attendees and restores it from session storage.
/// </summary>
public class AttendanceService
{
    public const string StorageKey = "eventease.attendance";

    private readonly BrowserSessionStorage sessionStorage;
    private readonly RegistrationService registrationService;
    private readonly List<AttendanceRecord> records = [];
    private bool initialized;

    public AttendanceService(BrowserSessionStorage sessionStorage, RegistrationService registrationService)
    {
        this.sessionStorage = sessionStorage;
        this.registrationService = registrationService;
    }

    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        if (initialized)
        {
            return;
        }

        await registrationService.InitializeAsync();

        var storedRecords = await sessionStorage.GetAsync<List<AttendanceRecord>>(StorageKey);
        records.Clear();

        if (storedRecords is not null)
        {
            foreach (var storedRecord in storedRecords)
            {
                var registration = registrationService.GetRegistrationById(storedRecord.RegistrationId);
                if (registration is null || registration.EventId != storedRecord.EventId)
                {
                    continue;
                }

                if (records.Any(record => record.RegistrationId == storedRecord.RegistrationId))
                {
                    continue;
                }

                records.Add(storedRecord);
            }
        }

        initialized = true;

        if (storedRecords is not null && records.Count != storedRecords.Count)
        {
            await PersistAsync();
        }

        NotifyStateChanged();
    }

    public IReadOnlyList<AttendanceRecord> GetRecordsForEvent(int eventId) =>
        records
            .Where(record => record.EventId == eventId)
            .ToList();

    public int GetAttendanceCount(int eventId) =>
        records.Count(record => record.EventId == eventId);

    public int GetNotYetAttendedCount(int eventId) =>
        registrationService.GetRegistrationCount(eventId) - GetAttendanceCount(eventId);

    public bool IsAttended(int registrationId) =>
        records.Any(record => record.RegistrationId == registrationId);

    public AttendanceStatus GetParticipationStatus(int registrationId) =>
        IsAttended(registrationId) ? AttendanceStatus.Attended : AttendanceStatus.NotYetAttended;

    public async Task<AttendanceResult> MarkAttendedAsync(int registrationId)
    {
        await InitializeAsync();

        var registration = registrationService.GetRegistrationById(registrationId);
        if (registration is null)
        {
            return AttendanceResult.Failure("Attendance can only be recorded for a registered attendee.");
        }

        if (IsAttended(registrationId))
        {
            return AttendanceResult.Failure("This attendee is already marked as attended.");
        }

        var record = new AttendanceRecord
        {
            RegistrationId = registration.Id,
            EventId = registration.EventId,
            AttendedAt = DateTime.Now
        };

        records.Add(record);
        await PersistAsync();
        NotifyStateChanged();
        return AttendanceResult.Success(record);
    }

    public async Task<AttendanceResult> CorrectAttendanceAsync(int registrationId)
    {
        await InitializeAsync();

        var registration = registrationService.GetRegistrationById(registrationId);
        if (registration is null)
        {
            return AttendanceResult.Failure("Attendance can only be corrected for a registered attendee.");
        }

        var existingRecord = records.FirstOrDefault(record => record.RegistrationId == registrationId);
        if (existingRecord is null)
        {
            return AttendanceResult.Failure("This attendee is not currently marked as attended.");
        }

        records.Remove(existingRecord);
        await PersistAsync();
        NotifyStateChanged();
        return AttendanceResult.Success();
    }

    public async Task ClearAsync()
    {
        records.Clear();
        await sessionStorage.RemoveAsync(StorageKey);
        initialized = true;
        NotifyStateChanged();
    }

    private async Task PersistAsync()
    {
        await sessionStorage.SetAsync(StorageKey, records);
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
