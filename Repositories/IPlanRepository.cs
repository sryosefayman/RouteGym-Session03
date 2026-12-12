using RouteGym.Models;

namespace RouteGym.Repositories;

public interface IPlanRepository
{
    IEnumerable<Plan> GetAll();
    Plan? GetById(int id);
    void Update(Plan plan);
    int Save();
}
