using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Newtonsoft.Json;
using Projekt_APP.DTOs;
using Projekt_APP.Models;

namespace Projekt_APP.Services
{
    public class CurrencyApiService
    {
        private readonly HttpClient _http = new HttpClient();
        private readonly IMapper _mapper;
        public CurrencyApiService(IMapper mapper) => _mapper = mapper;

        public async Task<Notowanie> PobierzAktualnyKursAsync(string kod)
        {
            var json = await _http.GetStringAsync($"http://api.nbp.pl/api/exchangerates/rates/a/{kod.ToLower()}/?format=json");
            var data = JsonConvert.DeserializeObject<NbpResponseDto>(json);
            return _mapper.Map<Notowanie>(data.Rates[0]);
        }
    }
}