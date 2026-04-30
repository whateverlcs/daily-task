using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Extensions;
using daily_task.Domain.Repositories;
using daily_task.Domain.Repositories.Reward;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Reward.Register
{
    public class RegisterRewardUseCase : IRegisterRewardUseCase
    {
        private readonly ILogger _logger = Log.ForContext<RegisterRewardUseCase>();
        private readonly IRewardWriteOnlyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegisterRewardUseCase(
            IRewardWriteOnlyRepository repository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Execute(RewardDisplayModel request)
        {
            _logger.Information("Registering reward | Name: {Name}", request.Name);

            Validate(request, _logger);

            try
            {
                var reward = _mapper.Map<Domain.Entities.Reward>(request);

                await _repository.Add(reward);

                await _unitOfWork.Commit();

                _logger.Information("Reward registered successfully | Name: {Name}", request.Name);
                return true;
            }
            catch(Exception e)
            {
                _logger.Error(e, "Error occurred while registering reward | Name: {Name}", request.Name);
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }

        private static void Validate(RewardDisplayModel request, ILogger logger)
        {
            var result = new RewardValidator().Validate(request);

            if (result.IsValid.IsFalse())
            {
                logger.Warning("Validation failed | Errors: {Errors}", result.Errors);
                throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).Distinct().ToList());
            }
        }
    }
}