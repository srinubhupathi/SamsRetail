using System;
using System.Configuration;
using System.Windows;

namespace SAMS.WPF
{
    public partial class App : Application
    {
        // Global settings
        public static int BusinessID { get; set; } = 1;
        public static string BusinessName { get; set; } = "SAMS Business";
        public static string ConnectionString { get; set; } = string.Empty;

        // Ledger IDs from SAMSConfigurations table
        public static int CashLedger { get; set; }
        public static int SaleLedger { get; set; }
        public static int PurchaseLedger { get; set; }
        public static int TaxLedger { get; set; }
        public static int DiscountLedger { get; set; }
        public static int SwipeLedger { get; set; }
        public static int PAYTM { get; set; }
        public static int GOOGLEPAY { get; set; }
        public static int PHONEPE { get; set; }
        public static bool DeleteRetain { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Load connection string from App.config
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["SAMSEntities"];
                if (cs != null) ConnectionString = cs.ConnectionString;

                var bizIDStr = ConfigurationManager.AppSettings["BusinessID"];
                if (int.TryParse(bizIDStr, out int bizID)) BusinessID = bizID;
            }
            catch { }
        }
    }
}
