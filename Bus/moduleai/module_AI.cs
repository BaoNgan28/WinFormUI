using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignWinForm.moduleAI
{
    // Cấu trúc phản hồi từ API /api/assistant
    public class AssistantResponse
    {
        public string response { get; set; }
        public bool action_performed { get; set; }
        public string error { get; set; }
    }

    // Cấu trúc sự kiện lịch (Google & Hutech)
    public class ScheduleEvent
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("start")]
        public string Start { get; set; } // Dữ liệu gốc: "2026-01-20T12:30"

        [JsonProperty("end")]
        public string End { get; set; }   // Dữ liệu gốc: "2026-01-20T16:45"

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("details")]
        public string Details { get; set; }

        // --- XỬ LÝ CONVERT DATETIME ---

        // 1. Convert Start string sang DateTime
        [JsonIgnore]
        public DateTime StartTime
        {
            get
            {
                // Parse chuỗi có dạng "yyyy-MM-ddTHH:mm"
                return DateTime.ParseExact(Start, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
            }
        }

        // 2. Convert End string sang DateTime (Thêm cái này để dễ dùng bên ngoài)
        [JsonIgnore]
        public DateTime EndTime
        {
            get
            {
                return DateTime.ParseExact(End, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
            }
        }

        // --- XỬ LÝ HIỂN THỊ (Tùy chọn) ---
        [JsonIgnore]
        public string FormattedTime => $"{StartTime:HH:mm} - {EndTime:HH:mm}";

        public override string ToString()
        {
            return $"Môn: {Summary}\nThời gian: {StartTime:dd/MM/yyyy} ({FormattedTime})\nPhòng: {Location}\n{Details}\n---";
        }
    }
    // không thể tái sử dụng ScheduleEvent được vì đã bị lỗi nên tạo mới
    public class ScheduleEventgg
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("start")]
        public string Start { get; set; }

        [JsonProperty("end")]
        public string End { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        // --- XỬ LÝ CONVERT DATETIME AN TOÀN ---

        [JsonIgnore]
        public DateTime StartTime
        {
            get
            {
                if (string.IsNullOrEmpty(Start)) return DateTime.MinValue;
                // Dùng DateTime.Parse để tự động xử lý các định dạng ISO từ API
                return DateTime.Parse(Start);
            }
        }

        [JsonIgnore]
        public DateTime EndTime
        {
            get
            {
                // Nếu API không trả về End, mặc định là Start + 1 tiếng để tránh lỗi
                if (string.IsNullOrEmpty(End)) return StartTime.AddHours(1);
                return DateTime.Parse(End);
            }
        }

        [JsonIgnore]
        public string FormattedTime => $"{StartTime:HH:mm} - {EndTime:HH:mm}";
    }
    public class ScheduleResponseGG
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("events")]
        public List<ScheduleEventgg> Events { get; set; } // Phải là List của class mới
    }
    // Wrapper cho danh sách sự kiện trả về
    public class ScheduleResponse
    {
        //HUYỂN TÊN THUỘC TÍNH SANG PASCALCASE VÀ DÙNG JSONPROPERTY ***

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("events")]
        public List<ScheduleEvent> Events { get; set; }
    }

    // Phản hồi STT
    public class SttResponse
    {
        public string text { get; set; }
        public string error { get; set; }
    }
    //Lấy ra thông tin deadline Classroom
    public class DeadlineResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("events")]
        public List<ScheduleEventgg> Events { get; set; }
    }

    public class AiResponse
    {
        public string response { get; set; }
        public string error { get; set; }
    }
}

