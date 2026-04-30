using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Repositories.Rank;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Rank.GetAllRanks
{
    public class GetAllRanksUseCase : IGetAllRanksUseCase
    {
        private readonly ILogger _logger = Log.ForContext<GetAllRanksUseCase>();
        private readonly IMapper _mapper;
        private readonly IRankReadOnlyRepository _repository;

        public GetAllRanksUseCase(
            IMapper mapper,
            IRankReadOnlyRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<IList<RankDisplayModel>> Execute()
        {
            _logger.Information("Searching for all ranks");

            try
            {
                var ranks = await _repository.GetAllRanks();

                var response = _mapper.Map<IList<RankDisplayModel>>(ranks);

                _logger.Information("All ranks retrieved successfully");

                return response;
            }
            catch(Exception e)
            {
                _logger.Error(e, "An error occurred while executing GetAllRanksUseCase.");
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }
    }
}