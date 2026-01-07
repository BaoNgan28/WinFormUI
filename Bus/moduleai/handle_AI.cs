using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DesignWinForm.moduleAI
{
    public class handle_AI
    {
        // Giá trị mặc định

        private AssistantService _assistant;

        // Public properties để có thể thay đổi hoặc lấy ra nếu cần
        public string CurrentNgrokUrl { get; set; }
        public string CurrentHutechToken { get; set; }

        // Constructor 2: Dùng cấu hình tùy chỉnh
        public handle_AI(string hutechToken)
        {
            CurrentNgrokUrl = Setting.ngrokUrl;
            CurrentHutechToken = hutechToken;
            _assistant = new AssistantService(CurrentNgrokUrl);
        }

        // 1. Chat với AI
        public async Task<(string response, bool actionPerformed)> ChatAsync(string userMessage)
        {
            try
            {
                // SỬA LỖI Ở ĐÂY: Dùng CurrentHutechToken thay vì hằng số cứng
                var result = await _assistant.ChatAsync(userMessage, CurrentHutechToken);

                // SỬA LỖI PROPERTY: response (thường) và action_performed (có gạch dưới)
                return (result.response, result.action_performed);
            }
            catch (Exception ex)
            {
                return ($"Lỗi kết nối: {ex.Message}", false);
            }
        }

        // 2. Speech to Text (STT)
        public async Task<string> SpeechToTextAsync(byte[] audioData, string fileName)
        {
            try
            {
                // Kiểm tra dữ liệu đầu vào
                if (audioData == null || audioData.Length == 0)
                    return "Dữ liệu âm thanh không hợp lệ.";

                // Gọi sang Service xử lý HTTP để gửi dữ liệu đi
                return await _assistant.SpeechToTextAsync(audioData, fileName);
            }
            catch (Exception ex)
            {
                return $"Lỗi xử lý STT: {ex.Message}";
            }
        }

        // 3. Text to Speech (TTS)
        public async Task<string> TextToSpeechAsync(string text)
        {
            try
            {
                string filename = $"speech_{DateTime.Now.Ticks}.mp3";
                string savedPath = await _assistant.TextToSpeechAsync(text, filename);
                return savedPath;
            }
            catch (Exception ex)
            {
                // Nên return null hoặc throw để Form biết mà xử lý
                throw new Exception($"Lỗi TTS: {ex.Message}");
            }
        }

        // 4. Lấy lịch Hutech
        public async Task<dynamic> GetHutechScheduleAsync()
        {
            try
            {
                // Dùng CurrentHutechToken để đảm bảo tính linh động
                return await _assistant.GetHutechScheduleAsync(CurrentHutechToken);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy lịch Hutech: {ex.Message}");
            }
        }

        // 5. Lấy lịch Google
        public async Task<dynamic> GetGoogleScheduleAsync()
        {
            try
            {
                return await _assistant.GetGoogleScheduleAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy lịch Google: {ex.Message}");
            }
        }
        // 6. Thêm sự kiện trực tiếp vào lịch Google
        public async Task<string> AddEventDirectAsync(string summary, string startTime, string description)
        {
            try
            {
                return await _assistant.AddEventDirectAsync(summary, startTime, description);
            }
            catch (Exception ex)
            {
                return $"Lỗi: {ex.Message}";
            }
        }
    }
}