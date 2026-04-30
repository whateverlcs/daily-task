using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Repositories.Task;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Task.GetAllTasks
{
    public class GetAllTasksUseCase : IGetAllTasksUseCase
    {
        private readonly ILogger _logger = Log.ForContext<GetAllTasksUseCase>();
        private readonly IMapper _mapper;
        private readonly ITaskReadOnlyRepository _repository;

        public GetAllTasksUseCase(
            IMapper mapper,
            ITaskReadOnlyRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<IList<TaskDisplayModel>> Execute()
        {
            _logger.Information("Searching for all tasks");

            try
            {
                var tasks = await _repository.GetAllTasksActive();

                var response = _mapper.Map<IList<TaskDisplayModel>>(tasks.OrderByDescending(x => x.CreatedOn));

                _logger.Information("All tasks retrieved successfully");

                return response;
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while executing GetAllTasksUseCase.");
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }
    }
}