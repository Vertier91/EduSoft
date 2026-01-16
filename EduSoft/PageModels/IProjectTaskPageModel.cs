using CommunityToolkit.Mvvm.Input;
using EduSoft.Models;

namespace EduSoft.PageModels;

public interface IProjectTaskPageModel
{
	IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
	bool IsBusy { get; }
}