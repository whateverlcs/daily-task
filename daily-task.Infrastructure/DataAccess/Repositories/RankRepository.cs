using daily_task.Domain.Repositories.Rank;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Entities = daily_task.Domain.Entities;

namespace daily_task.Infrastructure.DataAccess.Repositories
{
    public class RankRepository : IRankReadOnlyRepository
    {
        private readonly DailyTaskDbContext _dbContext;
        private readonly ILogger _logger = Log.ForContext<RankRepository>();

        public RankRepository(DailyTaskDbContext dbContext) => _dbContext = dbContext;

        async Task<IList<Entities.Rank>> IRankReadOnlyRepository.GetAllRanks()
        {
            try
            {
                _logger.Information("Searching all active ranks in database");

                return await _dbContext
                    .Ranks
                    .AsNoTracking()
                    .Where(rank => rank.Active)
                    .ToListAsync();
            }
            catch (Exception e)
            {
                _logger.Error(e, "An error occurred while getting all active ranks");
                return new List<Entities.Rank>();
            }
        }
    }
}