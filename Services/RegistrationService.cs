using EventManagement.Api.Models;
using EventManagement.Api.Repositories;

namespace EventManagement.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IUserRepository _userRepository;

    public RegistrationService(
        IRegistrationRepository registrationRepository,
        IEventRepository eventRepository,
        IUserRepository userRepository)
    {
        _registrationRepository = registrationRepository;
        _eventRepository = eventRepository;
        _userRepository = userRepository;
    }

    public Registration? CreateRegistration(Guid eventId, Guid userId)
    {
        var ev = _eventRepository.GetById(eventId);
        if (ev is null)
        {
            return null;
        }

        var user = _userRepository.GetById(userId);
        if (user is null)
        {
            return null;
        }

        var existingRegistrations = _registrationRepository.GetByEventId(eventId);
        if (existingRegistrations.Any(r => r.UserId == userId))
        {
            return null;
        }

        if (existingRegistrations.Count >= ev.Capacity)
        {
            return null;
        }

        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            UserId = userId,
            RegisteredAt = DateTime.UtcNow,
            Status = "Confirmed"
        };

        return _registrationRepository.Add(registration);
    }
}