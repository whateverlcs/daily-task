using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Entities;
using daily_task.Domain.Repositories.Task;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Task.GetById
{
    public class GetTaskByIdUseCase : IGetTaskByIdUseCase
    {
        private readonly ILogger _logger = Log.ForContext<GetTaskByIdUseCase>();
        private readonly IMapper _mapper;
        private readonly ITaskReadOnlyRepository _repository;

        public GetTaskByIdUseCase(
            IMapper mapper,
            ITaskReadOnlyRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<TaskDisplayModel> Execute(long taskId)
        {
            _logger.Information("Searching for task with ID {TaskId}", taskId);

            var task = await _repository.GetById(taskId);

            if (task is null)
            {
                _logger.Warning("Task with ID {TaskId} not found", taskId);
                throw new NotFoundException(ResourceMessagesException.TASK_NOT_FOUND);
            }

            try
            {
                var response = _mapper.Map<TaskDisplayModel>(task);

                _logger.Information("Task with ID {TaskId} retrieved successfully", taskId);

                return response;
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while executing GetTaskByIdUseCase.");
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }
    }
}