using RouteGym.Data;
using RouteGym.Models;

namespace RouteGym.Repositories;

public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _context;

    public PlanRepository(GymDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Plan> GetAll() => _context.Plans.ToList();

    public Plan? GetById(int id) => _context.Plans.Find(id);

    public void Update(Plan plan) => _context.Plans.Update(plan);

    public int Save() => _context.SaveChanges();
}
