using Composite.API.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Composite.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompositeController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public CompositeController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("default");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventApplication>>> GetEventApplications()
        {
            try
            {
                // Настройки для десериализации JSON
                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                // 1. Получаем заявки
                var applicationsResponse = await _httpClient.GetAsync("https://localhost:7000/api/Applications");
                if (!applicationsResponse.IsSuccessStatusCode)
                    return StatusCode(500, $"Applications.API недоступен. Статус: {applicationsResponse.StatusCode}");

                var applicationsJson = await applicationsResponse.Content.ReadAsStringAsync();
                var applications = JsonSerializer.Deserialize<List<ApplicationDto>>(applicationsJson, jsonOptions);
                
                if (applications == null)
                    return StatusCode(500, "Не удалось десериализовать данные из Applications.API. JSON: " + applicationsJson);

                // 2. Получаем события
                var eventsResponse = await _httpClient.GetAsync("https://localhost:7198/api/Events");
                if (!eventsResponse.IsSuccessStatusCode)
                    return StatusCode(500, $"Events.API недоступен. Статус: {eventsResponse.StatusCode}");

                var eventsJson = await eventsResponse.Content.ReadAsStringAsync();
                var events = JsonSerializer.Deserialize<List<EventDto>>(eventsJson, jsonOptions);
                
                if (events == null)
                    return StatusCode(500, "Не удалось десериализовать данные из Events.API. JSON: " + eventsJson);

                // 3. Объединяем данные
                var result = new List<EventApplication>();
                
                if (applications == null || !applications.Any())
                    return Ok(result); // Возвращаем пустой список, если нет заявок

                foreach (var app in applications)
                {
                    var eventItem = events?.FirstOrDefault(e => e.Id == app.EventId);
                    result.Add(new EventApplication
                    {
                        ApplicationId = app.Id,
                        ParticipantName = app.ParticipantName,
                        CarModel = app.CarModel,
                        Status = app.Status,
                        EventTitle = eventItem?.Title ?? "Неизвестное событие",
                        EventLocation = eventItem?.Location ?? "Неизвестное место",
                        EventDate = eventItem?.Date ?? DateTime.MinValue
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка: {ex.Message}");
            }
        }
    }

    // DTO классы для десериализации
    public class ApplicationDto
    {
        public int Id { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string CarModel { get; set; } = string.Empty;
        public int EventId { get; set; }
        public string Status { get; set; } = string.Empty; 
    }

    public class EventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public string TrackType { get; set; } = string.Empty;
        public int MaxParticipants { get; set; }
        public string Status { get; set; } = string.Empty; 
    }
}