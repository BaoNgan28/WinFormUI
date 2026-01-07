using DesignWinForm;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Oauth2.v2;
using Google.Apis.Oauth2.v2.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

public class GoogleHelper
{


    private static string[] Scopes = {
        Oauth2Service.Scope.UserinfoProfile,
        Oauth2Service.Scope.UserinfoEmail
    };

    public async Task<Userinfo> LoginAsync()
    {
        UserCredential credential;
        try
        {
            // Khởi tạo receiver tự chế
            var myReceiver = new MyCustomReceiver();

            credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                new ClientSecrets
                {
                    ClientId = Setting.ClientId,
                    ClientSecret = Setting.ClientSecret
                },
                Scopes,
                "user",
                CancellationToken.None,
                new FileDataStore(Setting.CredPathCalandar, true),
                myReceiver // Sử dụng receiver mới tại đây
            );

            var service = new Oauth2Service(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "YourAppName",
            });

            return await service.Userinfo.Get().ExecuteAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi đăng nhập: " + ex.Message);
        }
    }
    // Hàm đăng xuất: Xóa token và xóa luôn cache của WebView nếu cần
    public void Logout()
    {
        // 1. Xóa token native
        var tokenPath = Path.Combine(Environment.CurrentDirectory, "token.json");
        if (Directory.Exists(tokenPath)) Directory.Delete(tokenPath, true);

        // 2. Xóa cache WebView (Tùy chọn, nếu muốn logout sạch sẽ hoàn toàn)
        string webViewCache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MyGoogleCalendarCache");
        if (Directory.Exists(webViewCache)) Directory.Delete(webViewCache, true);
    }
}