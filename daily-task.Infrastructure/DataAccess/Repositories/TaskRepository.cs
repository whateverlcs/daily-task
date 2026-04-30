using daily_task.Domain.Repositories.Task;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Entities = daily_task.Domain.Entities;

namespace daily_task.Infrastructure.DataAccess.Repositories
{
    public class TaskRepository : ITaskWriteOnlyRepository, ITaskReadOnlyRepository, ITaskUpdateOnlyRepository
    {
        private readonly DailyTaskDbContext _dbContext;
        private readonly ILogger _logger = Log.ForContext<TaskRepository>();

        public TaskRepository(DailyTaskDbContext dbContext) => _dbContext = dbContext;

        public async Task Add(Entities.Task task)
        {
            try
            {
                _logger.Information("Adding task in database | TaskId: {TaskId}", task.Id);

                await _dbContext.Tasks.AddAsync(task);
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while adding task | TaskId: {TaskId}", task.Id);
            }
        }

        async Task<Entities.Task?> ITaskReadOnlyRepository.GetById(long taskId)
        {
            try
            {
                _logger.Information("Searching task by id in database | TaskId: {TaskId}", taskId);

                return await _dbContext
                    .Tasks
                    .AsNoTracking()
                    .FirstOrDefaultAsync(task => task.Active && task.Id == taskId);
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while getting task by id | TaskId: {TaskId}", taskId);
                return null;
            }
        }

        async Task<IList<Entities.Task>> ITaskReadOnlyRepository.GetAllTasksActive()
        {
            try
            {
                _logger.Information("Searching all active tasks in database");

                return await _dbContext
                    .Tasks
                    .AsNoTracking()
                    .Where(task => task.Active)
                    .ToListAsync();
            }
            catch (Exception e)
            {
                _logger.Error(e, "An error occurred while getting all active tasks");
                return new List<Entities.Task>();
            }
        }

        async Task<Entities.Task?> ITaskUpdateOnlyRepository.GetById(long taskId)
        {
            try
            {
                _logger.Information("Searching task by id for update in database | TaskId: {TaskId}", taskId);

                return await _dbContext
                    .Tasks
                    .FirstOrDefaultAsync(task => task.Active && task.Id == taskId);
            }
            catch (Exception e)
            {
                _logger.Error(e, "An error occurred while getting task by id for update | TaskId: {TaskId}", taskId);
                return null;
            }
        }

        public void Update(Entities.Task task)
        {
            try
            {
                _logger.Information("Updating task in database | TaskId: {TaskId}", task.Id);

                _dbContext.Tasks.Update(task);
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while updating task | TaskId: {TaskId}", task.Id);
            }
        }
    }
}