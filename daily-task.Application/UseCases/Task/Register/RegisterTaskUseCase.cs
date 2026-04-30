using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Extensions;
using daily_task.Domain.Repositories;
using daily_task.Domain.Repositories.Task;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Task.Register
{
    public class RegisterTaskUseCase : IRegisterTaskUseCase
    {
        private readonly ILogger _logger = Log.ForContext<RegisterTaskUseCase>();
        private readonly ITaskWriteOnlyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegisterTaskUseCase(
            ITaskWriteOnlyRepository repository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Execute(NewTask request)
        {
            _logger.Information("Registering task | Name: {Name}", request.Name);

            Validate(request, _logger);

            try
            {
                var task = _mapper.Map<Domain.Entities.Task>(request);

                await _repository.Add(task);

                await _unitOfWork.Commit();

                _logger.Information("Task registered successfully | Name: {Name}", request.Name);
                return true;
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while executing RegisterTaskUseCase.");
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