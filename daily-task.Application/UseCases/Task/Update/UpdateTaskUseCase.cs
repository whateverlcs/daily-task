using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Entities;
using daily_task.Domain.Extensions;
using daily_task.Domain.Repositories;
using daily_task.Domain.Repositories.Task;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Task.Update
{
    public class UpdateTaskUseCase : IUpdateTaskUseCase
    {
        private readonly ILogger _logger = Log.ForContext<UpdateTaskUseCase>();
        private readonly ITaskUpdateOnlyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateTaskUseCase(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ITaskUpdateOnlyRepository repository)
        {
            _unitOfWork = unitOfWork;
            _repository = repository;
            _mapper = mapper;
        }

        public async System.Threading.Tasks.Task<bool> Execute(long taskId, NewTask request)
        {
            _logger.Information("Updating task | TaskId: {TaskId}", taskId);

            Validate(request, _logger);

            var task = await _repository.GetById(taskId);

            if (task is null)
            {
                _logger.Warning("Task not found | TaskId: {TaskId}", taskId);
                throw new NotFoundException(ResourceMessagesException.TASK_NOT_FOUND);
            }

            try
            {
                _mapper.Map(request, task);

                _repository.Update(task);

                await _unitOfWork.Commit();

                _logger.Information("Task updated successfully | TaskId: {TaskId}", taskId);

                return true;
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while updating task | TaskId: {TaskId}", taskId);
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }

        private static void Validate(NewTask request, ILogger logger)
        {
            var result = new TaskValidator().Validate(request);

            if (result.IsValid.IsFalse())
            {
                logger.Warning("Validation failed | Errors: {Errors}", result.Errors);
                throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).Distinct().ToList());
            }
        }
    }
}