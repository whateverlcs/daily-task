using daily_task.Domain.Repositories.Reward;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Entities = daily_task.Domain.Entities;

namespace daily_task.Infrastructure.DataAccess.Repositories
{
    public class RewardRepository : IRewardWriteOnlyRepository, IRewardReadOnlyRepository, IRewardUpdateOnlyRepository
    {
        private readonly DailyTaskDbContext _dbContext;
        private readonly ILogger _logger = Log.ForContext<RewardRepository>();

        public RewardRepository(DailyTaskDbContext dbContext) => _dbContext = dbContext;

        public async Task Add(Entities.Reward reward)
        {
            try
            {
                _logger.Information("Adding reward in database | RewardId: {RewardId}", reward.Id);

                await _dbContext.Rewards.AddAsync(reward);
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while adding reward | RewardId: {RewardId}", reward.Id);
            }
        }

        async Task<Entities.Reward?> IRewardReadOnlyRepository.GetById(long rewardId)
        {
            try
            {
                _logger.Information("Searching reward by id in database | RewardId: {RewardId}", rewardId);

                return await _dbContext
                    .Rewards
                    .AsNoTracking()
                    .FirstOrDefaultAsync(reward => reward.Active && reward.Id == rewardId);
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while getting reward by id | RewardId: {RewardId}", rewardId);
                return null;
            }
        }
        async Task<IList<Entities.Reward>> IRewardReadOnlyRepository.GetAllRewardsActive()
        {
            try
            {
                _logger.Information("Searching all active rewards in database");

                return await _dbContext
                    .Rewards
                    .AsNoTracking()
                    .Where(reward => reward.Active)
                    .ToListAsync();
            }
            catch (Exception e)
            {
                _logger.Error(e, "An error occurred while getting all active rewards");
                return new List<Entities.Reward>();
            }
        }

        async Task<Entities.Reward?> IRewardUpdateOnlyRepository.GetById(long rewardId)
        {
            try
            {
                _logger.Information("Searching reward by id for update in database | RewardId: {RewardId}", rewardId);

                return await _dbContext
                    .Rewards
                    .FirstOrDefaultAsync(reward => reward.Active && reward.Id == rewardId);
            }
            catch (Exception e)
            {
                _logger.Error(e, "An error occurred while getting reward by id for update | RewardId: {RewardId}", rewardId);
                return null;
            }
        }

        public void Update(Entities.Reward reward)
        {
            try
            {
                _logger.Information("Updating reward in database | RewardId: {RewardId}", reward.Id);

                _dbContext.Rewards.Update(reward);
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while updating reward | RewardId: {RewardId}", reward.Id);
            }
        }
    }
}