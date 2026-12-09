using System.Globalization;
using RAFIQ.Core.Interfaces;
using RAFIQ.Desktop.Views;

namespace RAFIQ.Desktop.Presenters;

public class LessonVideoPresenter : PresenterBase
{
    private readonly ILessonVideoView _view;
    private readonly IOnlineCourseService _courseService;
    private readonly IAuthManager _authManager;
    private bool _isLoading;
    private string? _lastValidUrl;

    public LessonVideoPresenter(
        ILessonVideoView view,
        IOnlineCourseService courseService,
        IAuthManager authManager)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
        _authManager = authManager ?? throw new ArgumentNullException(nameof(authManager));

        _view.CanOpenInBrowser = false;
        _view.FetchVideoRequested += OnFetchVideoRequested;
        _view.OpenInBrowserRequested += OnOpenInBrowserRequested;
        _view.CloseRequested += (_, _) => _view.CloseForm();
    }

    private async void OnFetchVideoRequested(object? sender, EventArgs e)
    {
        if (_isLoading)
            return;

        _view.ErrorMessage = string.Empty;
        _view.VideoResultText = string.Empty;
        _view.CanOpenInBrowser = false;
        _lastValidUrl = null;

        if (!_authManager.IsAuthenticated)
        {
            _view.ErrorMessage = "You must be logged in to access lesson videos.";
            return;
        }

        if (!int.TryParse(_view.LessonIdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var lessonId) || lessonId < 1)
        {
            _view.ErrorMessage = "Lesson ID must be a positive integer (>= 1).";
            return;
        }

        _isLoading = true;
        _view.IsLoading = true;

        try
        {
            string? videoResult = null;
            var success = await ExecuteApiAsync(
                apiCall: async () => { videoResult = await _courseService.GetLessonVideoAsync(lessonId); },
                setGeneralError: msg => _view.ErrorMessage = msg);

            if (success)
            {
                var display = videoResult ?? string.Empty;
                _view.VideoResultText = display;

                if (IsValidHttpUrl(display))
                {
                    _lastValidUrl = display;
                    _view.CanOpenInBrowser = true;
                }
            }
        }
        finally
        {
            _isLoading = false;
            _view.IsLoading = false;
        }
    }

    private void OnOpenInBrowserRequested(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_lastValidUrl))
        {
            _view.OpenUrlInBrowser(_lastValidUrl);
        }
    }

    public static bool IsValidHttpUrl(string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
