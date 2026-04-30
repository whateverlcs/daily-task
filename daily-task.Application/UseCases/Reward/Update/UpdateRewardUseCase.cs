using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Extensions;
using daily_task.Domain.Repositories;
using daily_task.Domain.Repositories.Reward;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Reward.Update
{
    public class UpdateRewardUseCase : IUpdateRewardUseCase
    {
        private readonly ILogger _logger = Log.ForContext<UpdateRewardUseCase>();
        private readonly IRewardUpdateOnlyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateRewardUseCase(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IRewardUpdateOnlyRepository repository)
        {
            _unitOfWork = unitOfWork;
            _repository = repository;
            _mapper = mapper;
        }

        public async System.Threading.Tasks.Task<bool> Execute(long rewardId, RewardDisplayModel request)
        {
            _logger.Information("Updating reward | RewardId: {RewardId}", rewardId);

            Validate(request, _logger);

            var reward = await _repository.GetById(rewardId);

            if (reward is null)
            {
                _logger.Warning("Reward not found | RewardId: {RewardId}", rewardId);
                throw new NotFoundException(ResourceMessagesException.REWARD_NOT_FOUND);
            }

            try
            {
                _mapper.Map(request, reward);

                _repository.Update(reward);

                await _unitOfWork.Commit();

                _logger.Information("Reward updated successfully | RewardId: {RewardId}", rewardId);

                return true;
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while updating reward | RewardId: {RewardId}", rewardId);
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