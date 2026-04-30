using Caliburn.Micro;
using daily_task.Application.Helpers;
using daily_task.Application.Models;
using daily_task.Application.UseCases.Profile.GetProfile;
using daily_task.Application.UseCases.Profile.Update;
using daily_task.Application.UseCases.Task.Register;
using daily_task.Domain.Entities;
using daily_task.Domain.Enums;
using daily_task.Exceptions.ExceptionsBase;
using Serilog;
using System.Collections.ObjectModel;
using ToastNotifications;
using ToastNotifications.Messages;

namespace daily_task.UI.ViewModels
{
    public class CreateTaskViewModel : Screen
    {
        private bool _enableFields = true;

        public bool EnableFields
        {
            get { return _enableFields; }
            set
            {
                _enableFields = value;
                NotifyOfPropertyChange(() => EnableFields);
            }
        }

        private bool _loading;

        public bool Loading
        {
            get { return _loading; }
            set
            {
                _loading = value;
                NotifyOfPropertyChange(() => Loading);
            }
        }

        private string _title = string.Empty;

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value;
                NotifyOfPropertyChange(() => Title);
            }
        }

        private PriorityDisplayModel _selectedPriority = new PriorityDisplayModel();

        public PriorityDisplayModel SelectedPriority
        {
            get { return _selectedPriority; }
            set
            {
                _selectedPriority = value;
                NotifyOfPropertyChange(() => SelectedPriority);
            }
        }

        private ObservableCollection<PriorityDisplayModel> _listPriority = new ObservableCollection<PriorityDisplayModel>();

        public ObservableCollection<PriorityDisplayModel> ListPriority
        {
            get { return _listPriority; }
            set
            {
                _listPriority = value;
                NotifyOfPropertyChange(() => ListPriority);
            }
        }

        private string _description = string.Empty;

        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
                NotifyOfPropertyChange(() => Description);
            }
        }

        private Notifier _notifier;

        private readonly IRegisterTaskUseCase _registerTaskUseCase;
        private readonly IGetProfileUseCase _getProfileUseCase;
        private readonly IUpdateProfileUseCase _updateProfileUseCase;
        private readonly ILogger _logger = Log.ForContext<CreateTaskViewModel>();

        public CreateTaskViewModel(IRegisterTaskUseCase registerTaskUseCase, IGetProfileUseCase getProfileUseCase, IUpdateProfileUseCase updateProfileUseCase, Notifier notifier)
        {
            _registerTaskUseCase = registerTaskUseCase;
            _getProfileUseCase = getProfileUseCase;
            _updateProfileUseCase = updateProfileUseCase;
            _notifier = notifier;
        }

        protected override void OnViewLoaded(object view)
        {
            base.OnViewLoaded(view);

            ListPriority.Clear();
            ListPriority = new ObservableCollection<PriorityDisplayModel>(PriorityHelper.GetPriorities());
        }

        public void CreateTask()
        {
            EnableFields = false;
            Loading = true;
            _ = CreateTasksAsync();
        }

        private async System.Threading.Tasks.Task CreateTasksAsync()
        {
            _logger.Information("Creating task | Title: {Title}, Description: {Description}, Priority: {Priority}", Title, Description, SelectedPriority?.Priority);

            try
            {
                var sucess = await _registerTaskUseCase.Execute(new NewTask
                {
                    Name = Title,
                    Description = Description,
                    Priority = SelectedPriority != null ? (Priority)SelectedPriority.Id : new Priority(),
                    Gold = SelectedPriority != null ? $"{((Priority)SelectedPriority.Id).GetRandomGold()}g" : string.Empty,
                    Active = true
                });

                if (sucess)
                {
                    await UpdateProfileAsync();

                    _logger.Information("Task created successfully | Title: {Title}, Description: {Description}, Priority: {Priority}", Title, Description, SelectedPriority?.Priority);
                    ShowMessageFlashAsync("Success", ["Task created successfully!"]);
                    ClearFields();
                }
                else
                {
                    _logger.Error("Failed to create task | Title: {Title}, Description: {Description}, Priority: {Priority}", Title, Description, SelectedPriority?.Priority);
                    ShowMessageFlashAsync("Error", ["An error occurred while creating the task."]);
                }
            }
            catch (ErrorOnValidationException ex)
            {
                _logger.Error("Validation error while creating task | Title: {Title}, Description: {Description}, Priority: {Priority}, Errors: {Errors}", Title, Description, SelectedPriority?.Priority, string.Join(", ", ex.GetErrorMessages()));
                ShowMessageFlashAsync("Error", [.. ex.GetErrorMessages()]);
            }
            catch (Exception)
            {
                _logger.Error("Unexpected error while creating task | Title: {Title}, Description: {Description}, Priority: {Priority}", Title, Description, SelectedPriority?.Priority);
                ShowMessageFlashAsync("Error", ["An unexpected error occurred."]);
            }
            finally
            {
                EnableFields = true;
                Loading = false;
            }
        }

        public async System.Threading.Tasks.Task UpdateProfileAsync()
        {
            var profile = await _getProfileUseCase.Execute();

            profile.TasksCreated += 1;

            await _updateProfileUseCase.Execute(profile);
        }

        public void ShowMessageFlashAsync(string messageType, List<string> messages)
        {
            foreach (var message in messages)
            {
                if (messageType == "Info")
                {
                    _notifier.ShowInformation(message);
                }
                else if (messageType == "Success")
                {
                    _notifier.ShowSuccess(message);
                }
                else if (messageType == "Error")
                {
                    _notifier.ShowError(message);
                }
            }
        }

        public void ClearFields()
        {
            Title = string.Empty;
            Description = string.Empty;
            SelectedPriority = null!;
        }

        public void ReturnToHome() => _ = ActiveView.OpenItem<IndexViewModel>();
    }
}