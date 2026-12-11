using System;
using ProjekPL_Gabungan.Database;
using ProjekPL_Gabungan.Models;
using ProjekPL_Gabungan.Utils;

namespace ProjekPL_Gabungan.Services
{
    public class DashboardService
    {
        private readonly TransaksiRepository _transaksiRepo = new TransaksiRepository();
        private readonly MenuRepository _menuRepo = new MenuRepository();

        public ServiceResult<DashboardSummary> GetDashboardSummary(int recentLimit = 10)
        {
            try
            {
                DashboardSummary summary = _transaksiRepo.GetDashboardMetrics();
                summary.RecentOrders = _transaksiRepo.GetRecentOrders(recentLimit);
                summary.PeringatanStok = _menuRepo.GetStokMenipisAtauHabis();
                return ServiceResult<DashboardSummary>.Ok(summary);
            }
            catch (Exception ex)
            {
                return ServiceResult<DashboardSummary>.Fail("Gagal memuat ringkasan dashboard: " + ex.Message);
            }
        }
    }
}
