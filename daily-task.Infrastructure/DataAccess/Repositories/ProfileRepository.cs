using daily_task.Domain.Repositories.Profile;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Entities = daily_task.Domain.Entities;

namespace daily_task.Infrastructure.DataAccess.Repositories
{
    public class ProfileRepository : IProfileWriteOnlyRepository, IProfileReadOnlyRepository, IProfileUpdateOnlyRepository
    {
        private readonly DailyTaskDbContext _dbContext;
        private readonly ILogger _logger = Log.ForContext<ProfileRepository>();

        public ProfileRepository(DailyTaskDbContext dbContext) => _dbContext = dbContext;

        public async Task Add(Entities.Profile profile)
        {
            try
            {
                _logger.Information("Adding profile in database | ProfileId: {ProfileId}", profile.Id);

                await _dbContext.Profile.AddAsync(profile);
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while adding profile | ProfileId: {ProfileId}", profile.Id);
            }
        }

        async Task<Entities.Profile?> IProfileReadOnlyRepository.GetProfile()
        {
            try
            {
                _logger.Information("Searching profile in database");

                return await _dbContext
                    .Profile
                    .AsNoTracking()
                    .FirstOrDefaultAsync(profile => profile.Active);
            }
            catch (Exception e)
            {
                _logger.Error(e, "An error occurred while getting profile");
                return null;
            }
        }

        async Task<Entities.Profile?> IProfileUpdateOnlyRepository.GetById(long profileId)
        {
            try
            {
                _logger.Information("Searching profile by id for update in database | ProfileId: {ProfileId}", profileId);

                return await _dbContext
                    .Profile
                    .FirstOrDefaultAsync(profile => profile.Active && profile.Id == profileId);
            }
            catch (Exception e)
            {
                _logger.Error(e, "An error occurred while getting profile by id for update | ProfileId: {ProfileId}", profileId);
                return null;
            }
        }

        public void Update(Entities.Profile profile)
        {
            try
            {
                _logger.Information("Updating profile in database | ProfileId: {ProfileId}", profile.Id);

                _dbContext.Profile.Update(profile);
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while updating profile | ProfileId: {ProfileId}", profile.Id);
            }
        }
    }
}