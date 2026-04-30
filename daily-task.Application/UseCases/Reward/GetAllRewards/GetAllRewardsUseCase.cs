using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Repositories.Reward;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Reward.GetAllRewards
{
    public class GetAllRewardsUseCase : IGetAllRewardsUseCase
    {
        private readonly ILogger _logger = Log.ForContext<GetAllRewardsUseCase>();
        private readonly IMapper _mapper;
        private readonly IRewardReadOnlyRepository _repository;

        public GetAllRewardsUseCase(
            IMapper mapper,
            IRewardReadOnlyRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<IList<RewardDisplayModel>> Execute()
        {
            _logger.Information("Searching for all rewards");

            try
            {
                var rewards = await _repository.GetAllRewardsActive();

                var response = _mapper.Map<IList<RewardDisplayModel>>(rewards.OrderByDescending(x => x.CreatedOn));

                _logger.Information("All rewards retrieved successfully");

                return response;
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while executing GetAllRewardsUseCase.");
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }
    }
}