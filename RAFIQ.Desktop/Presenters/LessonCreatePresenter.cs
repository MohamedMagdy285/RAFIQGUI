using System.Globalization;
using RAFIQ.Core.Constants;
using RAFIQ.Core.DTOs.Requests;
using RAFIQ.Core.DTOs.Responses;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class LessonCreatePresenter : PresenterBase
{
    private readonly ILessonCreateView _view;
    private readonly IOnlineCourseService _courseService;
    private readonly IAuthManager _authManager;
    private bool _isSubmitting;
    private CancellationTokenSource? _uploadCts;

    public LessonCreatePresenter(
        ILessonCreateView view,
        IOnlineCourseService courseService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.SubmitRequested += OnSubmitRequested;
        _view.CancelUploadRequested += (_, _) => _uploadCts?.Cancel();
        _view.CancelRequested += (_, _) =>
        {
            _uploadCts?.Cancel();
            _view.CloseForm();
        };
    }

    private async void OnSubmitRequested(object? sender, EventArgs e)
    {
        if (_isSubmitting)
            return;

        _view.ErrorMessage = string.Empty;

        if (!_authManager.IsInRole(AppRoles.Instructor))
        {
            _view.ErrorMessage = "Only users with the Instructor role can add lessons.";
            return;
        }

        var title = _view.LessonTitle.Trim();
        var description = _view.Description.Trim();
        var videoPath = _view.VideoFilePath?.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            _view.ErrorMessage = "Lesson title is required.";
            return;
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            _view.ErrorMessage = "Lesson description is required.";
            return;
        }

        if (!int.TryParse(_view.SectionIdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var sectionId) || sectionId < 1)
        {
            _view.ErrorMessage = "Section ID must be a positive integer (>= 1).";
            return;
        }

        if (string.IsNullOrWhiteSpace(videoPath) || !File.Exists(videoPath))
        {
            _view.ErrorMessage = "Please select a valid video file.";
            return;
        }

        _isSubmitting = true;
        _uploadCts = new CancellationTokenSource();
        var token = _uploadCts.Token;
        _view.IsLoading = true;
        _view.UpdateUploadProgress(0, "Preparing upload...");

        var progress = new Progress<UploadProgressInfo>(info =>
        {
            if (!token.IsCancellationRequested)
                _view.UpdateUploadProgress(info.Percentage, info.StatusMessage);
        });

        try
        {
            LessonResponse? created = null;
            var request = new CreateLessonRequest
            {
                Title = title,
                Description = description,
                VideoFilePath = videoPath,
                SectionId = sectionId
            };

            var success = await ExecuteApiAsync(
                apiCall: async () => { created = await _courseService.CreateLessonAsync(request, progress, token); },
                setGeneralError: msg => _view.ErrorMessage = msg,
                cancellationToken: token);

            if (success && created is not null)
            {
                _view.UpdateUploadProgress(100, "Upload complete.");
                _view.ShowSuccessAndClose(
                    $"Lesson uploaded successfully.\n\nLesson ID: {created.Id}\nSection ID: {created.SectionId}\nDuration: {created.DurationInSeconds}s");
            }
        }
        finally
        {
            _uploadCts.Dispose();
            _uploadCts = null;
            _isSubmitting = false;
            _view.IsLoading = false;
        }
    }
}
