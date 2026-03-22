using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;
using SAMSData;
using System.Globalization;
namespace SAMSClient
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static int BusinessID = 0;
        public static int UserLevel = 1;
        public static string UserName = "";
        public static List<int> VendorsLedgerGroup = new List<int> {1};
        public static List<int> CustomerLedgerGroup = new  List<int> {1};
        public static List<int> VoucherLedgerGroup =  new List<int> {1};
        public static Business businessData;
        public static int LastPrintCount = 0;
        public static int ItemCopiesCount = 4;
        public static int PurchaseLedger=0;
        public static int SaleLedger = 0;
        public static int DiscountLedger = 0;
        public static int FHLedger = 0;
        public static int TaxLedger = 0;
        public static int CashLedger = 0;
        public static int SwipeLedger = 0;
        public static int PAYTM = 0;
        public static int GOOGLEPAY = 0;
        public static int PHONEPE = 0;
        public static double  Tax = 0;
        public static int PurchaseTaxType = 1;
        public static int SaleTaxType = 1;
        public static bool IsEnabledServiceModule = false;
        public static bool IsEnabledRetailModule = false;
        public static int CodeType = 2;
        public static string Accessories = "";
        public static string SizeLabel = "";
        public static bool ShowDP = true;
        public static bool ShowSalePrice = false;
        public static bool ShowSize = true;
        public static int BillType = 1;
        public static bool UseAmountTax = false;
        public static double AmountLimitMaxTax = 12;
        public static double AmountLimitMinTax = 5;
        public static double TaxAmountLimitValue = 1001;
        public static string AmountTaxGroups = "1,2";
        public static bool DeleteRetain = false;
        public static bool AutoEntry = false;
        public static bool AutoPrint= false;
        public static bool ShowMRPPopup = true;
        public static CultureInfo EnglishIndia = new CultureInfo("en-IN");
        public static System.Globalization.NumberFormatInfo CurrencyFormat = new
       System.Globalization.CultureInfo(EnglishIndia.ToString()).NumberFormat;
        public static readonly string specifier = "#,0.00;(#,0.00)";
        

    }
}
