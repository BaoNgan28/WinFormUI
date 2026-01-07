using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static Google.Apis.Requests.BatchRequest;

namespace DesignWinForm.moduleAI
{
    public class AssistantService
    {
        private readonly HttpClient _httpClient;
        private string _baseUrl;

        // Constructor: Chỉ cần truyền URL Ngrok vào đây
        public AssistantService(string ngrokUrl)
        {
            _baseUrl = ngrokUrl.TrimEnd('/');
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(60); // Tăng timeout vì AI xử lý lâu
        }

        /// <summary>
        /// Gửi mảng byte âm thanh lên server để lấy văn bản (STT)
        /// </summary>
        public async Task<string> SpeechToTextAsync(byte[] audioData, string fileName)
        {
            if (audioData == null || audioData.Length == 0) return "Dữ liệu âm thanh trống.";

            using (var content = new MultipartFormDataContent())
            {
                var fileContent = new ByteArrayContent(audioData);
                // Thiết lập Header để Server Python nhận diện đúng loại file
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/mpeg");

                content.Add(fileContent, "file", fileName);

                try
                {
                    var response = await _httpClient.PostAsync($"{_baseUrl}/api/voice/stt", content);
                    var json = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode) return $"Lỗi Server ({response.StatusCode}): {json}";

                    var result = JsonConvert.DeserializeObject<SttResponse>(json);
                    return string.IsNullOrEmpty(result.error) ? result.text : $"Lỗi STT: {result.error}";
                }
                catch (Exception ex)
                {
                    return $"Lỗi kết nối: {ex.Message}";
                }
            }
        }

        /// <summary>
        /// Chat với trợ lý ảo (có thể kèm token Hutech để xem lịch học)
        /// </summary>
        public async Task<AssistantResponse> ChatAsync(string message, string hutechToken = null)
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(message), "message");

            if (!string.IsNullOrEmpty(hutechToken))
            {
                content.Add(new StringContent(hutechToken), "hutech_token");
            }

            var response = await _httpClient.PostAsync($"{_baseUrl}/api/assistant", content);
            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<AssistantResponse>(json);
        }

        /// <summary>
        /// Chuyển văn bản thành file âm thanh (TTS) và lưu xuống máy
        /// </summary>
        public async Task<string> TextToSpeechAsync(string text, string savePath)
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(text), "text");

            var response = await _httpClient.PostAsync($"{_baseUrl}/api/voice/tts", content);

            if (response.IsSuccessStatusCode)
            {
                using (var fs = new FileStream(savePath, FileMode.Create))
                {
                    await response.Content.CopyToAsync(fs);
                }
                return savePath;
            }
            return null;
        }

        /// <summary>
        /// Lấy lịch học Hutech
        /// </summary>
        public async Task<List<ScheduleEvent>> GetHutechScheduleAsync(string token)
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(token), "token");

            var response = await _httpClient.PostAsync($"{_baseUrl}/api/tkb/hutech", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ScheduleResponse>(json);

            return result?.Events ?? new List<ScheduleEvent>();
        }

        /// <summary>
        /// Lấy lịch Google Cá nhân
        /// </summary>
        public async Task<List<ScheduleEventgg>> GetGoogleScheduleAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/tkb/google");
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ScheduleResponseGG>(json);

            return result?.Events ?? new List<ScheduleEventgg>();
        }
        /// <summary>
        /// hàm này thêm lịch trực tiếp vào hệ thống mà không cần qua AI
        /// </summary>  
        public async Task<string> AddEventDirectAsync(string summary, string startTime, string description)
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(summary), "summary");
            content.Add(new StringContent(startTime), "start_time");
            content.Add(new StringContent(description ?? ""), "description");

            var response = await _httpClient.PostAsync($"{_baseUrl}/api/calendar/add_direct", content);
            var json = await response.Content.ReadAsStringAsync();

            // Bạn có thể tạo class response hoặc parse đơn giản
            dynamic result = JsonConvert.DeserializeObject(json);
            return result.message;
        }
        /// <summary>
        /// Lấy danh sách các Deadline từ Google Classroom (Calendar Deadline)
        /// </summary>
        /// <returns>Danh sách các sự kiện Deadline</returns>
        public async Task<List<ScheduleEventgg>> GetDeadlinesAsync()
        {
            try
            {
                // Gọi API GET tới endpoint deadline
                var response = await _httpClient.GetAsync($"{_baseUrl}/api/tkb/deadline");

                // Đọc nội dung JSON trả về
                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonConvert.DeserializeObject<DeadlineResponse>(json);
                    return result?.Events ?? new List<ScheduleEventgg>();
                }
                else
                {
                    // Có thể log lỗi ở đây nếu cần
                    return new List<ScheduleEventgg>();
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi kết nối hoặc parse JSON
                Console.WriteLine($"Lỗi khi lấy Deadline: {ex.Message}");
                return new List<ScheduleEventgg>();
            }
        }
        public async Task<AiResponse> OptimizeTasksAsync(string tasksJson)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    // Thiết lập URL API của bạn (ngrok/localhost)
                    client.BaseAddress = new Uri("URL_SERVER_CUA_BAN");

                    var content = new MultipartFormDataContent();
                    content.Add(new StringContent(tasksJson), "tasks_json");

                    var response = await client.PostAsync("/api/assistant/optimize-tasks", content);
                    var responseString = await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject<AiResponse>(responseString);
                }
            }
            catch (Exception ex)
            {
                return new AiResponse { error = ex.Message };
            }
        }

    }
}
