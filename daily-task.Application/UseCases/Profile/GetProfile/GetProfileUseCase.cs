using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Repositories;
using daily_task.Domain.Repositories.Profile;
using daily_task.Domain.Repositories.Rank;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Profile.GetProfile
{
    public class GetProfileUseCase : IGetProfileUseCase
    {
        private readonly ILogger _logger = Log.ForContext<GetProfileUseCase>();
        private readonly IMapper _mapper;
        private readonly IProfileReadOnlyRepository _repositoryReadProfile;
        private readonly IProfileWriteOnlyRepository _repositoryWriteProfile;
        private readonly IRankReadOnlyRepository _repositoryRank;
        private readonly IUnitOfWork _unitOfWork;

        public GetProfileUseCase(
            IMapper mapper,
            IProfileReadOnlyRepository repositoryReadProfile,
            IProfileWriteOnlyRepository repositoryWriteProfile,
            IRankReadOnlyRepository repositoryRank,
            IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _repositoryReadProfile = repositoryReadProfile;
            _repositoryWriteProfile = repositoryWriteProfile;
            _repositoryRank = repositoryRank;
            _unitOfWork = unitOfWork;
        }

        public async Task<ProfileDisplayModel> Execute()
        {
            _logger.Information("Searching for user profile");

            try
            {
                var ranks = await _repositoryRank.GetAllRanks();
                var profile = await _repositoryReadProfile.GetProfile();

                if (profile is null)
                {
                    _logger.Warning("Profile not found — creating default profile");

                    profile = new Domain.Entities.Profile
                    {
                        User = "John Doe",
                        TasksCreated = 0,
                        TasksCompleted = 0,
                        GoldEarned = 0,
                        GoldSpent = 0,
                        GoldBalance = 0,
                        ClaimedRewards = 0,
                        RankId = ranks.First().Id
                    };

                    await _repositoryWriteProfile.Add(profile);

                    await _unitOfWork.Commit();

                    _logger.Information("Default profile created successfully | User: {User}", profile.User);
                }

                var response = _mapper.Map<ProfileDisplayModel>(profile);

                response.Rank = ranks.First(r => r.Id == profile.RankId).Name;

                _logger.Information("Profile loaded | User: {User} | Rank: {Rank} | Gold: {Gold}",
                    profile.User, response.Rank, profile.GoldBalance);

                return response;
            }
            catch (Exception e)
            {
                _logger.Error(e, "Error while fetching user profile");
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }
    }
}