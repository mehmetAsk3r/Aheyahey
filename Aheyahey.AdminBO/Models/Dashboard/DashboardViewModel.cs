using DtoLayer.Management;
using DtoLayer.Subscription;

namespace Aheyahey.AdminBO.Models.Dashboard;

public sealed record KpiCard(string Title, long Value, string Icon, string Controller);
public sealed record ActivityGroup(string Title, string Icon, string Controller, List<DashboardActivity> Items);

public sealed class DashboardViewModel(DashboardDto data)
{
    public DashboardDto Data => data;
    public List<PackageCount> PlanShares => data.PlanShares;
    public int TotalMembers => PlanShares.Sum(x => x.Members);
    public int PaidPercent => TotalMembers == 0 ? 0 :
        (int)Math.Round(PlanShares.Where(x => x.Level != PlanLevel.Free).Sum(x => x.Members) * 100m / TotalMembers);
    public int SharePercent(PackageCount share) => TotalMembers == 0 ? 0 :
        (int)Math.Round(share.Members * 100m / TotalMembers);

    public KpiCard[] Kpis =>
    [
        new("Toplam kullanıcı", data.Users, "users", "Users"),
        new("Toplam şarkı", data.Songs, "music", "Songs"),
        new("Toplam sanatçı", data.Artists, "mic", "Artists"),
        new("Toplam albüm", data.Albums, "disc", "Albums")
    ];

    public ActivityGroup[] Groups =>
    [
        new("Son kayıtlar", "user-plus", "Users", data.Registrations),
        new("Son yüklemeler", "upload", "Media", data.Uploads),
        new("Yönetici işlemleri", "history", "History", data.Actions)
    ];
}
