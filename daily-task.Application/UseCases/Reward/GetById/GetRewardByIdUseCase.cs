using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Repositories.Reward;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Reward.GetById
{
    public class GetRewardByIdUseCase : IGetRewardByIdUseCase
    {
        private readonly ILogger _logger = Log.ForContext<GetRewardByIdUseCase>();
        private readonly IMapper _mapper;
        private readonly IRewardReadOnlyRepository _repository;

        public GetRewardByIdUseCase(
            IMapper mapper,
            IRewardReadOnlyRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<RewardDisplayModel> Execute(long rewardId)
        {
            _logger.Information("Searching for reward with ID {RewardId}", rewardId);

            var reward = await _repository.GetById(rewardId);

            if (reward is null)
            {
                _logger.Warning("Reward with ID {RewardId} not found", rewardId);
                throw new NotFoundException(ResourceMessagesException.REWARD_NOT_FOUND);
            }

            try
            {
                var response = _mapper.Map<RewardDisplayModel>(reward);

                _logger.Information("Reward with ID {RewardId} retrieved successfully", rewardId);

                return response;
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while executing GetRewardByIdUseCase.");
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }
    }
}