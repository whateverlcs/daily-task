using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Repositories;
using daily_task.Domain.Repositories.Profile;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Profile.Register
{
    public class RegisterProfileUseCase : IRegisterProfileUseCase
    {
        private readonly ILogger _logger = Log.ForContext<RegisterProfileUseCase>();
        private readonly IProfileWriteOnlyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegisterProfileUseCase(
            IProfileWriteOnlyRepository repository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Execute(ProfileDisplayModel request)
        {
            _logger.Information("Creating new user profile | User: {User}", request.User);

            try
            {
                var profile = _mapper.Map<Domain.Entities.Profile>(request);

                await _repository.Add(profile);

                await _unitOfWork.Commit();

                _logger.Information("User Profile created successfully | User: {User}", profile.User);

                return true;
            }
            catch(Exception e)
            {
                _logger.Error(e, "Error while creating user profile");
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }
    }
}