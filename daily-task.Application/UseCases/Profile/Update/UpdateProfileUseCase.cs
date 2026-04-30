using AutoMapper;
using daily_task.Application.Models;
using daily_task.Domain.Repositories;
using daily_task.Domain.Repositories.Profile;
using daily_task.Exceptions;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;

namespace daily_task.Application.UseCases.Profile.Update
{
    public class UpdateProfileUseCase : IUpdateProfileUseCase
    {
        private readonly ILogger _logger = Log.ForContext<UpdateProfileUseCase>();
        private readonly IProfileUpdateOnlyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateProfileUseCase(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IProfileUpdateOnlyRepository repository)
        {
            _unitOfWork = unitOfWork;
            _repository = repository;
            _mapper = mapper;
        }

        public async System.Threading.Tasks.Task<bool> Execute(ProfileDisplayModel request)
        {
            _logger.Information("Updating user profile | User: {User}", request.User);

            var profile = await _repository.GetById(request.Id);

            if (profile is null)
            {
                _logger.Warning("Profile not found | Id: {Id}", request.Id);
                throw new NotFoundException(ResourceMessagesException.PROFILE_NOT_FOUND);
            }

            try
            {
                _mapper.Map(request, profile);

                _repository.Update(profile);

                await _unitOfWork.Commit();

                _logger.Information("Profile updated successfully | User: {User}", request.User);
                return true;
            }
            catch(Exception e)
            {
                _logger.Error(e, "Error while updating user profile | User: {User}", request.User);
                throw new UnhandledException(ResourceMessagesException.UNHANDLED_ERROR);
            }
        }
    }
}