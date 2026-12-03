using System.Net.Http.Json;
using MeshLink.Dashboard.Models;

namespace MeshLink.Dashboard.Services;

public class MeshLinkService(HttpClient http)
{
    public async Task<List<Device>> GetDevicesAsync()
    {
        return await http.GetFromJsonAsync<List<Device>>(
            "api/devices") ?? [];
    }

    public async Task<DeviceState?> GetStateAsync(Guid uid)
    {
        return await http.GetFromJsonAsync<DeviceState>(
            $"api/devices/{uid}/state");
    }

    public async Task SetAsync(
        Guid uid, string key, object value)
    {
        var values = new Dictionary<string, object>
        {
            [key] = value
        };

        var response = await http.PostAsJsonAsync(
            $"api/devices/{uid}/set", values);

        response.EnsureSuccessStatusCode();
    }

    public async Task EnablePairingAsync()
    {
        var response = await http.PostAsync(
            "api/pairing/enable", null);

        response.EnsureSuccessStatusCode();
    }

    public async Task DisablePairingAsync()
    {
        var response = await http.PostAsync(
            "api/pairing/disable", null);

        response.EnsureSuccessStatusCode();
    }

    public async Task ConfigureAsync(
        Guid uid, string name, int reportInterval)
    {
        var response = await http.PutAsJsonAsync(
            $"api/devices/{uid}/config",
            new { name, reportInterval });

        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> GetPairingStatusAsync()
    {
        var status = await http.GetFromJsonAsync<PairingStatus>(
            "api/pairing/status");

        return status?.Enabled ?? false;
    }

    public async Task<DeviceConfiguration?> GetConfigurationAsync(Guid uid)
    {
        return await http.GetFromJsonAsync<DeviceConfiguration>(
            $"api/devices/{uid}/config");
    }

    public async Task RemoveDeviceAsync(Guid uid)
    {
        var response = await http.DeleteAsync(
            $"api/devices/{uid}");

        response.EnsureSuccessStatusCode();
    }

    public async Task<List<AutomationRule>> GetAutomationsAsync()
    {
        return await http.GetFromJsonAsync<List<AutomationRule>>(
            "api/automations") ?? [];
    }

    public async Task CreateAutomationAsync(
        AutomationRequest request)
    {
        var response = await http.PostAsJsonAsync(
            "api/automations", request);

        await EnsureAutomationSuccess(response);
    }

    public async Task UpdateAutomationAsync(
        Guid id, AutomationRequest request)
    {
        var response = await http.PutAsJsonAsync(
            $"api/automations/{id}", request);

        await EnsureAutomationSuccess(response);
    }

    public async Task SetAutomationEnabledAsync(
        Guid id, bool enabled)
    {
        var response = await http.PatchAsync(
            $"api/automations/{id}/enabled" +
            $"?enabled={enabled.ToString().ToLowerInvariant()}",
            null);

        await EnsureAutomationSuccess(response);
    }

    public async Task DeleteAutomationAsync(Guid id)
    {
        var response = await http.DeleteAsync(
            $"api/automations/{id}");

        await EnsureAutomationSuccess(response);
    }

    private static async Task EnsureAutomationSuccess(
        HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                await response.Content.ReadAsStringAsync());
        }
    }
}