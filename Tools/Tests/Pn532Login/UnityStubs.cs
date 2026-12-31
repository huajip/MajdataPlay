// Narrow test doubles compile and drive production LoginManager control flow.
// They do not simulate Unity rendering, actual server authorization or hardware.
using System.Net;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace Cysharp.Threading.Tasks
{
    [AsyncMethodBuilder(typeof(UniTaskBuilder))]
    public readonly struct UniTask(Task task)
    {
        public TaskAwaiter GetAwaiter() => (task ?? Task.CompletedTask).GetAwaiter();
        public static Task SwitchToThreadPool() => Task.CompletedTask;
        public static Task SwitchToMainThread(CancellationToken token = default) => Task.CompletedTask;
        public static Task Yield() => Task.Delay(1);
        public static Task Delay(int milliseconds, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
    public struct UniTaskBuilder
    {
        private AsyncTaskMethodBuilder builder;
        public static UniTaskBuilder Create() => new() { builder = AsyncTaskMethodBuilder.Create() };
        public UniTask Task => new(builder.Task);
        public void SetResult() => builder.SetResult();
        public void SetException(Exception e) => builder.SetException(e);
        public void SetStateMachine(IAsyncStateMachine machine) => builder.SetStateMachine(machine);
        public void Start<T>(ref T machine) where T : IAsyncStateMachine => builder.Start(ref machine);
        public void AwaitOnCompleted<TA,TS>(ref TA awaiter,ref TS machine) where TA:INotifyCompletion where TS:IAsyncStateMachine => builder.AwaitOnCompleted(ref awaiter,ref machine);
        public void AwaitUnsafeOnCompleted<TA,TS>(ref TA awaiter,ref TS machine) where TA:ICriticalNotifyCompletion where TS:IAsyncStateMachine => builder.AwaitUnsafeOnCompleted(ref awaiter,ref machine);
    }
    [AsyncMethodBuilder(typeof(UniTaskGenericBuilder<>))]
    public readonly struct UniTask<T>(Task<T> task)
    {
        public TaskAwaiter<T> GetAwaiter() => (task ?? System.Threading.Tasks.Task.FromResult(default(T)!)).GetAwaiter();
    }
    public struct UniTaskGenericBuilder<T>
    {
        private AsyncTaskMethodBuilder<T> builder;
        public static UniTaskGenericBuilder<T> Create() => new() { builder = AsyncTaskMethodBuilder<T>.Create() };
        public UniTask<T> Task => new(builder.Task);
        public void SetResult(T value) => builder.SetResult(value);
        public void SetException(Exception e) => builder.SetException(e);
        public void SetStateMachine(IAsyncStateMachine machine) => builder.SetStateMachine(machine);
        public void Start<TM>(ref TM machine) where TM : IAsyncStateMachine => builder.Start(ref machine);
        public void AwaitOnCompleted<TA,TS>(ref TA awaiter,ref TS machine) where TA:INotifyCompletion where TS:IAsyncStateMachine => builder.AwaitOnCompleted(ref awaiter,ref machine);
        public void AwaitUnsafeOnCompleted<TA,TS>(ref TA awaiter,ref TS machine) where TA:ICriticalNotifyCompletion where TS:IAsyncStateMachine => builder.AwaitUnsafeOnCompleted(ref awaiter,ref machine);
    }
    [AsyncMethodBuilder(typeof(UniTaskVoidBuilder))]
    public readonly struct UniTaskVoid(Task task)
    {
        public Task AsTask() => task;
        public void Forget() { }
    }
    public struct UniTaskVoidBuilder
    {
        private AsyncTaskMethodBuilder builder;
        public static UniTaskVoidBuilder Create() => new() { builder = AsyncTaskMethodBuilder.Create() };
        public UniTaskVoid Task => new(builder.Task);
        public void SetResult() => builder.SetResult();
        public void SetException(Exception e) => builder.SetException(e);
        public void SetStateMachine(IAsyncStateMachine machine) => builder.SetStateMachine(machine);
        public void Start<T>(ref T machine) where T : IAsyncStateMachine => builder.Start(ref machine);
        public void AwaitOnCompleted<TA,TS>(ref TA awaiter,ref TS machine) where TA:INotifyCompletion where TS:IAsyncStateMachine => builder.AwaitOnCompleted(ref awaiter,ref machine);
        public void AwaitUnsafeOnCompleted<TA,TS>(ref TA awaiter,ref TS machine) where TA:ICriticalNotifyCompletion where TS:IAsyncStateMachine => builder.AwaitUnsafeOnCompleted(ref awaiter,ref machine);
    }
}
namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)] public sealed class SerializeField : Attribute { }
    public class MonoBehaviour
    {
        public CancellationTokenSource DestroyCts = new();
        public bool isActiveAndEnabled { get; set; } = true;
        public CancellationToken destroyCancellationToken => DestroyCts.Token;
    }
    public static class Application { public static CancellationToken exitCancellationToken => CancellationToken.None; }
    public class GameObject
    {
        public bool Active;
        public void SetActive(bool active) => Active=active;
        public T GetComponent<T>() where T:new() => new();
    }
    public struct Color
    {
        public Color(float r,float g,float b) { }
        public static Color white => new(1,1,1);
        public static Color red => new(1,0,0);
    }
    public class Texture2D { public Texture2D(int width,int height) { } public void LoadImage(byte[] png) { } }
    public class Sprite { }
}
namespace QRCoder
{
    public sealed class QRCodeGenerator
    {
        public enum ECCLevel { Q }
        public static string LastLocation;
        public object CreateQrCode(string location, ECCLevel level) { LastLocation=location; return new object(); }
    }
    public sealed class PngByteQRCode
    {
        public PngByteQRCode(object data) { }
        public byte[] GetGraphic(int size, bool quietZones) => Array.Empty<byte>();
    }
}
namespace UnityEngine.UI
{
    public class RawImage { public UnityEngine.Texture2D texture; public UnityEngine.Color color; }
}
namespace TMPro
{
    public class TextMeshProUGUI { public string text; public UnityEngine.Color color; }
    public class TMP_InputField
    {
        public sealed class Changed { public void AddListener(Action<string> action) { } }
        public readonly Changed onValueChanged=new();
        public string text="";
        public bool readOnly,richText;
        public bool interactable=true,isFocused;
        public void Select() { }
        public void ActivateInputField() { }
        public void DeactivateInputField() { }
        public void MoveTextEnd(bool value) { }
    }
}
namespace MajdataPlay.Behaviours.UI
{
    public class ButtonAnimation
    {
        public bool Active;
        public void SetActive(bool visible) => Active = visible;
    }
}
namespace MajdataPlay.Buffers
{
    public class PooledList<T> : List<T>, IDisposable { public void Dispose() { } }
}
namespace MajdataPlay.Diagnostics
{
    public static class MajDebug
    {
        public static readonly System.Collections.Concurrent.ConcurrentQueue<string> InfoMessages = new();
        public static readonly System.Collections.Concurrent.ConcurrentQueue<string> ErrorMessages = new();
        public static readonly System.Collections.Concurrent.ConcurrentQueue<string> WarningMessages = new();
        public static void LogException(Exception exception) { }
        public static void LogException(string tag, Exception exception) { }
        public static void LogError(object text) { ErrorMessages.Enqueue(text.ToString()); }
        public static void LogError(string tag, object text) { ErrorMessages.Enqueue(text.ToString()); }
        public static void LogWarning(string tag, object text) { WarningMessages.Enqueue(text.ToString()); }
        public static void LogDebug(object text) { }
        public static void LogInfo(object text) { InfoMessages.Enqueue(text.ToString()); }
        public static void LogInfo(string tag, object text) { InfoMessages.Enqueue(text.ToString()); }
    }
}
namespace MajdataNet.Client
{
    public enum ApiErrorKind { None, Timeout, Transport, InvalidResponse, Http }
    public sealed class ApiError { public ApiErrorKind Kind { get; set; } }
    public class ApiResult
    {
        public bool IsSuccess { get; set; } = true;
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
        public ApiError Error { get; set; }
    }
    public sealed class ApiResult<T> : ApiResult
    {
        public T Value { get; set; }
        public Uri Location { get; set; }
    }
}
namespace MajdataNet.Client.Models
{
    public sealed class AuthorizationRequest { public string RequestId { get; set; } = ""; }
    public sealed class AuthorizationCheck
    {
        public bool IsPending { get; set; }
        public UserProfile UserInfo { get; set; }
    }
    public sealed class UserProfile { public string Username { get; set; } = ""; public string DisplayName { get; set; } = ""; public string AvatarId { get; set; } = ""; }
    public sealed class AccountScore { }
}
namespace MajdataPlay.IO
{
    public enum UiTrigger { Pressed, ClickCompleted }
    [Flags]
    public enum UiLoginCommandFlags { None = 0, RefreshQrCode = 1, Cancel = 2, Submit = 4 }
    public struct UiInputFrame { public bool IsValid { get; set; } }
    public interface IUiInputHandler
    {
        void HandleInput(ref UiInputContext context);
        void CancelInput();
    }
    public interface IUiInputRoot : IUiInputHandler
    {
        MajScenes InputScene { get; }
    }
    public struct UiInputContext
    {
        public UiInputFrame Frame;
        public bool TryConsume(object action, UiTrigger trigger) => false;
    }
    public sealed class LoginInputActions
    {
        public object UsernameFocus = new(), PasswordFocus = new(), UsernameClear = new(), PasswordClear = new();
        public object RefreshQr = new(), Cancel = new(), Submit = new();
        public void CancelAll() { }
    }
    public struct UiCommandMailbox
    {
        public void Clear() { }
        public void Expire(UiInputFrame frame) { }
        public void Enqueue(UiInputFrame frame, uint stage, UiLoginCommandFlags commands) { }
        public UiLoginCommandFlags Consume(UiInputFrame frame, uint stage)
        {
            var c = UiLoginCommandFlags.None;
            if (Interlocked.Exchange(ref InputManager.Refresh, 0) == 1) c |= UiLoginCommandFlags.RefreshQrCode;
            if (Interlocked.Exchange(ref InputManager.Cancel, 0) == 1) c |= UiLoginCommandFlags.Cancel;
            if (Interlocked.Exchange(ref InputManager.PlainLogin, 0) == 1) c |= UiLoginCommandFlags.Submit;
            return c;
        }
    }
    public static class UiInputRouter
    {
        public static void Register(IUiInputRoot root) { }
        public static void Unregister(IUiInputRoot root) { }
    }
    public static class InputManager
    {
        public static int Refresh, Cancel, PlainLogin;
        public static UiInputFrame CurrentUiFrame => new() { IsValid = true };
    }
}
namespace MajdataPlay
{
    public static class TextExtensions { public static string i18n(this string value,params object[] args) => value; }
    public static class Majdata<T> where T : class
    {
        public static T Instance { get; set; }
        public static void Free() { Instance = null; }
    }
}
namespace MajdataPlay.Net
{
    using MajdataNet.Client;
    using MajdataNet.Client.Models;

    public sealed class ApiEndpoint
    {
        public string Name = "Mock";
        public Uri Url = new("https://login.example/api/");
        public bool AutoLogin;
        public string Username = "", Password = "";
    }
    public sealed class MachineSession
    {
        private readonly ApiEndpointContext _ctx;
        public MachineSession(ApiEndpointContext ctx) { _ctx = ctx; }
        public async Task<ApiResult<AuthorizationRequest>> RequestAuthorizationAsync(object machine, CancellationToken token = default)
        {
            var id = Interlocked.Increment(ref Online.Requests);
            if (_ctx.Endpoint.Url.Host == Online.FailRequestHost)
                return new ApiResult<AuthorizationRequest> { IsSuccess = false, StatusCode = HttpStatusCode.ServiceUnavailable };
            if (Online.DelayRequest != null) await Online.DelayRequest.Task;
            if (token.IsCancellationRequested)
                return new ApiResult<AuthorizationRequest> { IsSuccess = false, StatusCode = HttpStatusCode.RequestTimeout };
            var loc = new Uri(_ctx.Endpoint.Url.GetLeftPart(UriPartial.Authority) + "/machine/authorize?auth-id=fake-" + id);
            return new ApiResult<AuthorizationRequest>
            {
                IsSuccess = true,
                StatusCode = HttpStatusCode.Created,
                Location = loc,
                Value = new AuthorizationRequest { RequestId = "fake-" + id },
            };
        }
    }
    public sealed class AccountSession
    {
        private readonly ApiEndpointContext _ctx;
        public AccountSession(ApiEndpointContext ctx) { _ctx = ctx; }
        public async ValueTask<string> LoginAsync(string username, string password, CancellationToken token = default)
        {
            Online.LastAccountToken = token;
            if (Online.DelayLogin != null) await Online.DelayLogin.Task;
            _ctx.UserProfile = Online.Profile ?? new UserProfile { Username = "test", DisplayName = "test", AvatarId = "avatar" };
            return null;
        }
        public async ValueTask<UserProfile> ConfirmAuthorizationAsync(UserProfile granted, CancellationToken token = default)
        {
            Interlocked.Increment(ref Online.ProfileCalls);
            Online.LastAccountToken = token;
            if (Online.DelayProfile != null) await Online.DelayProfile.Task;
            _ctx.UserProfile = Online.Profile ?? granted;
            return _ctx.UserProfile;
        }
        public ValueTask<AccountScore[]> GetScoresAsync(CancellationToken token = default) => ValueTask.FromResult(Array.Empty<AccountScore>());
        public async ValueTask<UnityEngine.Sprite> GetAvatarAsync(string id, CancellationToken token = default, Action<string, bool> onError = null)
        {
            Interlocked.Increment(ref Online.AvatarCalls);
            Online.LastAccountToken = token;
            if (Online.DelayAvatar != null) await Online.DelayAvatar.Task;
            onError?.Invoke("late-avatar-callback", true);
            return new UnityEngine.Sprite();
        }
    }
    public sealed class FakeMachineClient
    {
        public async Task<ApiResult<AuthorizationCheck>> CheckAuthorizationAsync(string id, CancellationToken token = default)
        {
            Interlocked.Increment(ref Online.Checks);
            var delayed = Interlocked.Exchange(ref Online.DelayCheck, null);
            var status = delayed == null ? Online.CheckStatus : await delayed.Task;
            if (status == HttpStatusCode.Accepted)
                return new ApiResult<AuthorizationCheck> { IsSuccess = true, StatusCode = status, Value = new AuthorizationCheck { IsPending = true } };
            if (status == HttpStatusCode.OK)
                return new ApiResult<AuthorizationCheck>
                {
                    IsSuccess = true,
                    StatusCode = status,
                    Value = new AuthorizationCheck { IsPending = false, UserInfo = Online.Profile ?? new UserProfile { Username = "test", DisplayName = "test", AvatarId = "avatar" } },
                };
            return new ApiResult<AuthorizationCheck> { IsSuccess = false, StatusCode = status };
        }
        public Task<ApiResult> RevokeAuthorizationAsync(string id, CancellationToken token = default)
        {
            Online.LastRevokeToken = token;
            Interlocked.Increment(ref Online.Revokes);
            return Task.FromResult(new ApiResult
            {
                IsSuccess = Online.RevokeSuccessfully,
                StatusCode = Online.RevokeSuccessfully ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable,
            });
        }
    }
    public sealed class FakeClient { public FakeMachineClient Machine { get; } = new(); }
    public sealed class ApiEndpointContext
    {
        public ApiEndpoint Endpoint;
        public string AuthUsername, AuthPassword;
        public UserProfile UserProfile;
        public MachineSession Machine { get; }
        public AccountSession Account { get; }
        public FakeClient Client { get; } = new();
        public ApiEndpointContext(ApiEndpoint endpoint)
        {
            Endpoint = endpoint;
            Machine = new MachineSession(this);
            Account = new AccountSession(this);
        }
        public void SetAvatar(UserProfile profile, UnityEngine.Sprite avatar) { UserProfile = profile; }
    }
    public static class Online
    {
        public static UserProfile Profile;
        public static TaskCompletionSource<bool> DelayAvatar, DelayProfile, DelayLogin;
        public static int AvatarCalls, ProfileCalls;
        public static CancellationToken LastAccountToken;
        public static int Requests, Revokes, Checks;
        public static bool RevokeSuccessfully = true;
        public static CancellationToken LastRevokeToken;
        public static HttpStatusCode CheckStatus = HttpStatusCode.Accepted;
        public static TaskCompletionSource<bool> DelayRequest;
        public static TaskCompletionSource<HttpStatusCode> DelayCheck;
        public static string FailRequestHost;
        private static readonly Dictionary<ApiEndpoint, ApiEndpointContext> s_ctx = new();
        public static ApiEndpointContext GetContext(ApiEndpoint endpoint)
        {
            if (!s_ctx.TryGetValue(endpoint, out var ctx)) s_ctx[endpoint] = ctx = new ApiEndpointContext(endpoint);
            return ctx;
        }
    }
}
namespace MajdataPlay
{
    public enum MajScenes { Title, List, Login }
    public static class MajEnv
    {
        public static Net.ApiEndpoint[] ApiEndpoints = [];
        public static TestSettings Settings = new();
        public static TestSettings SystemSettings => Settings;
        public static class Online
        {
            public static Net.ApiEndpointContext GetContext(Net.ApiEndpoint endpoint) => Net.Online.GetContext(endpoint);
        }
    }
    public sealed class TestSettings { public MajdataPlay.Scenes.Login.Pn532NfcOptions NFC {get;set;}=new(); [JsonIgnore] public TestSettings Network=>this;[JsonIgnore] public TestSettings Online=>this;[JsonIgnore] public object Machine=>this; }
    public static class MajTimeline { public static float UnscaledDeltaTime => 1f; }
    public static class ScoreManager { public static void LoadOnlineScores(Net.ApiEndpoint endpoint, MajdataNet.Client.Models.AccountScore[] scores) { } public static Task MigrateLegacyScoresAsync(IEnumerable<Song> songs,CancellationToken t)=>Task.CompletedTask; }
    public static class MajInstances { public static SceneSwitcher SceneSwitcher=new(); }
    public class SceneSwitcher
    {
        public static MajScenes LastScene=MajScenes.Title;
        public static TaskCompletionSource<bool> DelayFadeOut;
        public Task FadeOutAsync()=>DelayFadeOut?.Task ?? Task.CompletedTask;
        public Task FadeInAsync()=>Task.CompletedTask;
        public void SwitchScene(string name,bool value) { }
        public void SetLoadingText(string text) { }
        public void SetLoadingText(string text,UnityEngine.Color color) { }
    }
    public static class SongStorage
    {
        public static Task RefreshOnline(IProgress<string> progress,CancellationToken t)=>Task.CompletedTask;
        public static IEnumerable<Collection> Collections=>Array.Empty<Collection>();
        public static Task RefreshRecommendAsync(IProgress<string> progress)=>Task.CompletedTask;
        public static Task<bool> RefreshUserOnlineFavAsync(IProgress<string> progress)=>Task.FromResult(true);
    }
}
namespace MajdataPlay.Settings.Sync
{
    public enum UserSettingAttachResult { Success, Degraded }
    public static class UserSettingSync
    {
        public static int Calls;
        public static TaskCompletionSource<bool> Delay;
        public static async ValueTask<UserSettingAttachResult> AttachAsync(MajdataPlay.Net.ApiEndpoint e,CancellationToken token)
        {
            Calls++;
            if(Delay!=null) await Delay.Task;
            token.ThrowIfCancellationRequested();
            return UserSettingAttachResult.Degraded;
        }
    }
}
namespace UnityEngine.Serialization
{
    [AttributeUsage(AttributeTargets.Field)] public class FormerlySerializedAsAttribute : Attribute { public FormerlySerializedAsAttribute(string name) { _ = name; } }
}
namespace MajdataPlay
{
    public class Collection { public IEnumerable<Song> GetOriginSnapshot()=>Array.Empty<Song>(); }
    public class Song { public bool IsOnline=>true; }
}
