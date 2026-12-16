using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Remont.Services.Interfaces;
using RemontShared.Models;

namespace Remont.Services.Api;

public class EquipmentApi : IEquipmentService
{

    private HttpClient _httpClient;
    public EquipmentApi()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("http://100.65.4.111:5000") };
    }
    public async Task<List<Role>?> GetAllRolesAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<Role>?>("api/Equipment/getRoles");
            if(response.Count < 1)
            {
                return null;
            }
            return response;
        }

        catch (Exception ex)
        {
            return null;
        }
    }
}
