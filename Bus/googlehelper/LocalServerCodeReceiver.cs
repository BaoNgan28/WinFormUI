using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

public class MyCustomReceiver : ICodeReceiver
{
    // Đường dẫn callback (thường là localhost)
    public string RedirectUri => "http://localhost:5000/";

    public async Task<AuthorizationCodeResponseUrl> ReceiveCodeAsync(AuthorizationCodeRequestUrl url, CancellationToken taskCancellationToken)
    {
        // 1. Mở trình duyệt để người dùng đăng nhập
        var authorizationUrl = url.Build().ToString();
        Process.Start(new ProcessStartInfo(authorizationUrl) { UseShellExecute = true });

        // 2. Tạo một HttpListener tạm thời để nghe phản hồi từ Google
        using (var listener = new HttpListener())
        {
            listener.Prefixes.Add(RedirectUri);
            listener.Start();

            // Đợi request trả về
            var context = await listener.GetContextAsync();
            var query = context.Request.QueryString;

            // 3. Gửi lại trang HTML "Xịn xò" cho trình duyệt
            string html = @"
            <html>
                <body style='font-family: sans-serif; display: flex; align-items: center; justify-content: center; height: 100vh; background: #f0f2f5;'>
                    <div style='background: white; padding: 40px; border-radius: 10px; box-shadow: 0 4px 12px rgba(0,0,0,0.1); text-align: center;'>
                        <h1 style='color: #4CAF50;'>✔ Xác thực thành công!</h1>
                        <p style='color: #555;'>Cảm ơn bạn. Bạn có thể đóng trình duyệt này và quay lại ứng dụng WinForms.</p>
                    </div>
                </body>
            </html>
                ";

            var buffer = System.Text.Encoding.UTF8.GetBytes(html);
            context.Response.ContentLength64 = buffer.Length;
            context.Response.ContentType = "text/html; charset=utf-8";
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();

            // 4. Trả kết quả về cho Google SDK xử lý tiếp (lấy Token)
            if (query.Get("error") != null)
            {
                return new AuthorizationCodeResponseUrl { Error = query.Get("error") };
            }

            return new AuthorizationCodeResponseUrl
            {
                Code = query.Get("code"),
                State = query.Get("state")
            };
        }
    }
}