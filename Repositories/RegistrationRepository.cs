using EventManagement.Api.Data;
using EventManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Api.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly ApplicationDbContext _context;

    public RegistrationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Registration> GetAll()
    {
        return _context.Registrations.ToList();
    }

    public Registration? GetById(Guid id)
    {
        return _context.Registrations.Find(id);
    }

    public Registration Add(Registration registration)
    {
        _context.Registrations.Add(registration);
        _context.SaveChanges();
        return registration;
    }

    public List<Registration> GetByEventId(Guid eventId)
    {
        return _context.Registrations.Where(r => r.EventId == eventId).ToList();
    }
}