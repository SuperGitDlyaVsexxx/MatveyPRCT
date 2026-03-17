using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace WPFStanki.Models.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:5118/api/";

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<List<T>> GetAllAsync<T>(string endpoint)
        {
            var response = await _httpClient.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<T>>(content);
            }
            return new List<T>();
        }

        public async Task<T> GetByIdAsync<T>(string endpoint, int id)
        {
            var response = await _httpClient.GetAsync($"{endpoint}/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(content);
            }
            return default(T);
        }

        public async Task<List<Repair>> GetRepairsByDefectIdAsync(int defectId)
        {
            return await GetAllAsync<Repair>($"Defect/{defectId}/repairs");
        }

        public async Task<List<Defect>> GetDefectsByMachineIdAsync(int machineId)
        {
            return await GetAllAsync<Defect>($"Machine/{machineId}/defects");
        }

        public async Task<bool> AddRepairAsync(Repair repair)
        {
            var json = JsonConvert.SerializeObject(repair);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Repair", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddOeeReportAsync(OeeReport report)
        {
            var json = JsonConvert.SerializeObject(report);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("OeeReport", content);
            return response.IsSuccessStatusCode;
        }
    }
}
