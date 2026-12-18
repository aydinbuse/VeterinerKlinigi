using System.ComponentModel;
using System.Security.Claims;
using System.Globalization;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

[McpServerToolType]
public class ClinicTools
{
    [McpServerTool(Name = "uygun_saatler"), Description("Hizmet için uygun hekimleri ve saatleri listeler. Tarih YYYY-MM-DD biçimindedir.")]
    public static async Task<object> Available(int hizmetId, string tarih, ClinicService service)
    {
        if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return new { hata = "Tarih YYYY-MM-DD biçiminde olmalıdır." };
        return await service.AvailableTimes(hizmetId, date);
    }

    [McpServerTool(Name = "asi_takvimi"), Description("Giriş yapan üyenin evcil hayvanının aşı kayıtlarını listeler.")]
    public static async Task<object> Vaccines(string hayvanAdi, ClinicService service, IHttpContextAccessor accessor)
    {
        var id = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id == null || !await service.OwnsPet(id, hayvanAdi)) return new { hata = "Evcil hayvan bulunamadı." };
        return await service.Vaccines(id, hayvanAdi);
    }

    [McpServerTool(Name = "randevu_olustur"), Description("Üyenin kendi hayvanı için bekleyen randevu oluşturur. Tarih ve saat YYYY-MM-DDTHH:mm biçimindedir.")]
    public static async Task<object> Create(int hayvanId, int hizmetId, int hekimId, string tarihSaat, ClinicService service, IHttpContextAccessor accessor)
    {
        var id = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id == null) return new { hata = "Yetkisiz istek." };
        if (!DateTime.TryParseExact(tarihSaat, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            return new { hata = "Tarih ve saat biçimi geçersiz." };
        var result = await service.SaveAppointment(new AppointmentForm { PetId = hayvanId, ServiceId = hizmetId, DoctorId = hekimId, Start = start }, id);
        if (result.Error != null) return new { hata = result.Error };
        return ClinicService.ToDto(result.Appointment!);
    }
}
