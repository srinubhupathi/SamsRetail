using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SAMSData;
using Excel = Microsoft.Office.Interop.Excel;

namespace SAMSClient
{
    public  class CommonUtilities
    {

        public static string GetLedgerBalance(int legerId)
        {
            SAMSManager sm = new SAMSManager();

            double amt = sm.GetLedgerBalance(legerId);
            sm = null;
            if (amt >= 0)
            {
                return "OS: " + amt + " Cr";
            }
            else
            {
                return "OS: " + Math.Abs(amt) + " Dr";
            }


        }

        public string ExportSaleDetailsListByCode(IQueryable<Sale> saleList1, IQueryable<SaleDetailsView> saleList, DateTime fromDate, DateTime toDate)
        {

            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    string specifier = "#,0#.00#;(#,0#.00#)";
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    xlWorkSheet.Cells[1][1] = "Sales Details for :";
                    xlWorkSheet.Cells[2][1] = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy");
              
                    int i = 5, j = 30;
                    xlWorkSheet.Cells[1][4] = "SalesCode";
                    xlWorkSheet.Cells[2][4] = "Date";
                    xlWorkSheet.Cells[3][4] = "BillNo";                   
                    xlWorkSheet.Cells[4][4] = "Net Amount";

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[4, j]].Font.Bold = true;
                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[4, j]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;


                    foreach (Sale sd in saleList1.OrderBy(s => s.SaleCategory))
                    {
                        xlWorkSheet.Cells[1][i] = sd.SaleCategory;
                        xlWorkSheet.Cells[2][i] = sd.TransactionDate;
                        xlWorkSheet.Cells[3][i] = sd.BillNumberPrefix + "/" + sd.BillNumberPrefix;
                        xlWorkSheet.Cells[4][i] = sd.NetAmount;
                     
                        i++;
                    }

                    i++;
                    xlWorkSheet.Cells[1][i] = "SalesCode";
                    
                    xlWorkSheet.Cells[2][i] = "Net Amount";

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[4, j]].Font.Bold = true;
                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[4, j]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    i++;
                    foreach (SaleDetailsView sd in saleList.OrderBy(s => s.SaleCategory))
                    {
                        xlWorkSheet.Cells[1][i] = sd.SaleCategory;
                   
                        xlWorkSheet.Cells[2][i] = sd.NetAmount;

                        i++;
                    }

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);

                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }


        public string ExportSaleDetailsList(IQueryable<StockSaleDetails> saleList, DateTime fromDate, DateTime toDate)
        {

            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    string specifier = "#,0#.00#;(#,0#.00#)";
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    xlWorkSheet.Cells[1][1] = "Sales Details for :";
                    xlWorkSheet.Cells[2][1] = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy");
                    xlWorkSheet.Cells[3][1] = "Total Sales:";
                    xlWorkSheet.Cells[4][1] = Convert.ToDouble(saleList.Sum(s => s.Amount)).ToString(specifier);
                    xlWorkSheet.Cells[3][2] = "Discount:";
                    xlWorkSheet.Cells[4][2] = Convert.ToDouble(saleList.Sum(s => s.Discount)).ToString(specifier);
                    xlWorkSheet.Cells[3][3] = "Net Sales:";
                    xlWorkSheet.Cells[4][3] = Convert.ToDouble(saleList.Sum(s => s.Netamount)).ToString(specifier);
                    int i = 5, j = 30;
                    xlWorkSheet.Cells[1][4] = "Product";
                    xlWorkSheet.Cells[2][4] = "Size";
                    xlWorkSheet.Cells[3][4] = "MRP";
                    xlWorkSheet.Cells[4][4] = "Sale Price";
                    xlWorkSheet.Cells[5][4] = "Quantity";
                    xlWorkSheet.Cells[6][4] = "Amount";
                    xlWorkSheet.Cells[7][4] = "Discount";
                    xlWorkSheet.Cells[8][4] = "Net Amount";

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[4, j]].Font.Bold = true;
                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[4, j]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;


                    foreach (StockSaleDetails sd in saleList.OrderBy(s => s.ProductName))
                    {
                        xlWorkSheet.Cells[1][i] = sd.ProductName;
                        xlWorkSheet.Cells[2][i] = sd.Size;
                        xlWorkSheet.Cells[3][i] = sd.MRP;
                        xlWorkSheet.Cells[4][i] = sd.SalePrice;
                        xlWorkSheet.Cells[5][i] = sd.Quantity;
                        xlWorkSheet.Cells[6][i] = sd.Amount;
                        xlWorkSheet.Cells[7][i] = sd.Discount;
                        xlWorkSheet.Cells[8][i] = sd.Netamount;

                        i++;
                    }

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);

                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }


        public  string ExportCustomerList(IQueryable<Sale> saleList, DateTime fromDate, DateTime toDate)
        {


            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    string specifier = "#,0#.00#;(#,0#.00#)";
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    
                    int i = 3, j = 30;
                    
                    xlWorkSheet.Cells[1][2] = "Customer Name";
                    xlWorkSheet.Cells[2][2] = "Phone";
                    
                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].Font.Bold = true;
                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;


                    foreach (Sale sd in saleList)
                    {
                        if (sd.Phone.Trim()!="")
                        {
                        xlWorkSheet.Cells[1][i] = sd.CustomerName;
                        xlWorkSheet.Cells[2][i] = sd.Phone ;
                        
                        i++;
                        }
                    }

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);

                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }

        
        public  string  ExportSaleList(IQueryable<Sale> saleList, DateTime fromDate, DateTime toDate)
        {

            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    string specifier = "#,0#.00#;(#,0#.00#)";
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    xlWorkSheet.Cells[1][1] = "Sales Details for :";
                    xlWorkSheet.Cells[2][1] = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy");
                    xlWorkSheet.Cells[3][1] = "Total Sales:";
                    xlWorkSheet.Cells[4][1] = Convert.ToDouble(saleList.Sum(s => s.NetAmount)).ToString(specifier);
                    int i = 3, j = 30;
                    xlWorkSheet.Cells[1][2] = "Date";
                    xlWorkSheet.Cells[2][2] = "Customer Name";
                    xlWorkSheet.Cells[3][2] = "Phone";
                    xlWorkSheet.Cells[4][2] = "Bill Type";
                    xlWorkSheet.Cells[5][2] = "Bill No.";
                    xlWorkSheet.Cells[6][2] = "Amount";

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].Font.Bold = true;
                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    

                    foreach (Sale sd in saleList.OrderBy(s => s.BillType).ThenBy(x=>x.BillNumber))
                    {

                        string billType = "";
                        if (sd.BillType == 2)
                        {
                            billType = "CREDIT";
                        }
                        else if (sd.BillType == 3)
                        {
                            billType = "SWIPE";
                        }
                        else if (sd.BillType == 4)
                        {
                            billType = "PAYTM";
                        }
                        else if (sd.BillType == 5)
                        {
                            billType = "GOOGLEPAY";
                        }
                        else if (sd.BillType == 6)
                        {
                            billType = "PHONEPE";
                        }
                        else
                        {
                            billType = "CASH";
                        }
                        xlWorkSheet.Cells[1][i] = Convert.ToDateTime( sd.TransactionDate).ToString("dd-MMM-yyyy");
                        xlWorkSheet.Cells[2][i] = sd.CustomerName;
                        xlWorkSheet.Cells[3][i] = sd.Phone;
                        xlWorkSheet.Cells[4][i] = billType;
                        xlWorkSheet.Cells[5][i] = sd.BillNumberPrefix + "/" + sd.BillNumber;
                        xlWorkSheet.Cells[6][i] = Convert.ToDouble(sd.NetAmount).ToString(specifier); 

                        i++;
                    }

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);
                                       
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }

        public string ExportPurchaseList(List<Purchase> purList, DateTime fromDate, DateTime toDate)
        {

            //   try
            // {
            string filename = "export.xls";
            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.DefaultExt = ".XLS";
            dlg.Filter = "XLSFiles|*.XLS";
            if (dlg.ShowDialog() == true)
            {
                filename = dlg.FileName;

                Excel.Application xlApp;
                Excel.Workbook xlWorkBook;
                Excel.Worksheet xlWorkSheet;
                Object misValue = System.Reflection.Missing.Value;
                xlApp = new Excel.Application();
                xlWorkBook = xlApp.Workbooks.Add(misValue);
                string specifier = "#,0#.00#;(#,0#.00#)";
                xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                xlWorkSheet.Cells[1][1] = "Purchase Details for :";
                xlWorkSheet.Cells[2][1] = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy");
                xlWorkSheet.Cells[3][1] = "Total Purchase:";
                xlWorkSheet.Cells[4][1] = Convert.ToDouble(purList.Sum(s => s.InvoiceAmount)).ToString(specifier);
                int i = 3, j = 30;

                xlWorkSheet.Cells[1][2] = "Date";
                xlWorkSheet.Cells[2][2] = "Vendor Name";

                xlWorkSheet.Cells[3][2] = "Invoice Date";
                xlWorkSheet.Cells[4][2] = "Invoice No.";
                xlWorkSheet.Cells[5][2] = "Amount";

                xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].Font.Bold = true;
                xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;


                foreach (Purchase sd in purList.OrderBy(s => s.InvoiceDate))
                {
                    xlWorkSheet.Cells[1][i] = sd.TransactionDate.ToString("dd-MMM-yyyy");

                    if (sd.Ledger != null)
                    {
                        xlWorkSheet.Cells[2][i] = sd.Ledger.LedgerName;
                    }
                    else
                    {
                        xlWorkSheet.Cells[2][i] = sd.VendorName == null ? "" : sd.VendorName;
                    }

                    xlWorkSheet.Cells[3][i] = sd.InvoiceDate;
                    xlWorkSheet.Cells[4][i] = sd.InvoiceNumber;
                    xlWorkSheet.Cells[5][i] = Convert.ToDouble(sd.InvoiceAmount).ToString(specifier);

                    i++;
                }

                xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                xlWorkBook.Close(true, misValue, misValue);
                xlApp.Quit();
                ReleaseObject(xlWorkSheet);
                ReleaseObject(xlWorkBook);
                ReleaseObject(xlApp);

            }
            //}
            //catch (Exception ex)
            //{
            //    return ex.Message;
            //}
            return "Data exported successfully";
        }


        public string ExportReturnSaleList(IQueryable<ReturnSale> saleList, DateTime fromDate, DateTime toDate)
        {

            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    string specifier = "#,0#.00#;(#,0#.00#)";
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    xlWorkSheet.Cells[1][1] = "Return Sales Details for :";
                    xlWorkSheet.Cells[2][1] = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy");
                    xlWorkSheet.Cells[3][1] = "Total Return Sales:";
                    xlWorkSheet.Cells[4][1] = Convert.ToDouble(saleList.Sum(s => s.NetAmount)).ToString(specifier);
                    int i = 3, j = 30;
                    xlWorkSheet.Cells[1][2] = "Date";
                    xlWorkSheet.Cells[2][2] = "Customer Name";
                    xlWorkSheet.Cells[3][2] = "Phone";
                    xlWorkSheet.Cells[4][2] = "Bill Type";
                    xlWorkSheet.Cells[5][2] = "Bill No.";
                    xlWorkSheet.Cells[6][2] = "Amount";

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].Font.Bold = true;
                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;



                    foreach (ReturnSale sd in saleList.OrderBy(s => s.BillNumber))
                    {

                        string billType = "";
                        if (sd.BillType == 2)
                        {
                            billType = "CREDIT";
                        }
                        else if (sd.BillType == 3)
                        {
                            billType = "SWIPE";
                        }
                        else
                        {
                            billType = "CASH";
                        }
                        xlWorkSheet.Cells[1][i] = Convert.ToDateTime(sd.TransactionDate).ToString("dd-MMM-yyyy");
                        xlWorkSheet.Cells[2][i] = sd.CustomerName;
                        xlWorkSheet.Cells[3][i] = sd.Phone;
                        xlWorkSheet.Cells[4][i] = billType;
                        xlWorkSheet.Cells[5][i] = sd.BillNumberPrefix + "/" + sd.BillNumber;
                        xlWorkSheet.Cells[6][i] = Convert.ToDouble(sd.NetAmount).ToString(specifier);

                        i++;
                    }

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);

                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }


        public string ExportPL(List<SaleDetailsView> saleList, List<SaleView> sales, DateTime fromDate, DateTime toDate)
        {

            var sList = from a in saleList
                        group a by new { a.ProductName, a.Size } into pgrp
                        select new
                        {
                            ProductName = pgrp.Key.ProductName,
                            Size = pgrp.Key.Size,                            
                            Quantity = pgrp.Sum(x => x.Quantity),
                            SaleValue = pgrp.Sum(x => x.NetAmount),
                            PurchaseValue = pgrp.Sum(x => x.Quantity * x.PurchasePrice),
                            DiscountAmount = pgrp.Sum(x => x.DiscountAmount),
                            // TaxAmout = pgrp.Sum(x=>x.TaxAmount)
                        };


            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    string specifier = "#,0#.00#;(#,0#.00#)";
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    xlWorkSheet.Cells[1][1] = "Sales Details for :";
                    xlWorkSheet.Cells[2][1] = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy");

                    int i = 3, j = 30;

                    xlWorkSheet.Cells[1][2] = "Product";
                    xlWorkSheet.Cells[2][2] = "Size";
                    xlWorkSheet.Cells[3][2] = "Quantity";
                    xlWorkSheet.Cells[4][2] = "Sale Value";
                    xlWorkSheet.Cells[5][2] = "Purchase Value";
                    xlWorkSheet.Cells[6][2] = "Discount";
                    xlWorkSheet.Cells[7][2] = "Profit";
                    xlWorkSheet.Cells[8][2] = "Loss";
                    

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].Font.Bold = true;
                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[2, j]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    double totProfit = 0;
                    double totLoss = 0;

                    foreach (var sd in sList.OrderBy(x => x.ProductName))
                    {
                        xlWorkSheet.Cells[1][i] = sd.ProductName;
                        xlWorkSheet.Cells[2][i] = sd.Size;
                        xlWorkSheet.Cells[3][i] = sd.Quantity;
                      //  if (!App.AutoEntry)
                            xlWorkSheet.Cells[4][i] = sd.SaleValue + sd.DiscountAmount;
                        //else
                          //  xlWorkSheet.Cells[5][i] = sd.SaleValue;

                        xlWorkSheet.Cells[5][i] = sd.PurchaseValue;
                        xlWorkSheet.Cells[6][i] = sd.DiscountAmount;
                        double profit = 0;
                        ////if (!App.AutoEntry)
                        //    profit = Convert.ToDouble(sd.SaleValue - sd.PurchaseValue);
                        //else
                            profit = Convert.ToDouble(sd.SaleValue - sd.DiscountAmount - sd.PurchaseValue);

                        xlWorkSheet.Cells[7][i] = profit < 0 ? 0 : profit;
                        totProfit = totProfit + (profit < 0 ? 0 : profit);
                        if (profit < 0)
                        {
                            xlWorkSheet.Cells[8][i] = profit;
                            totLoss += profit;
                        }
                        i++;
                    }

                    double totSales = 0, totPurchase = 0, totDsicount = 0;
                    //if (!App.AutoEntry)
                        totSales = Convert.ToDouble(sList.Sum(x => x.SaleValue)) + Convert.ToDouble(sList.Sum(x => x.DiscountAmount));
                    //else
                      //  totSales = Convert.ToDouble(sList.Sum(x => x.SaleValue));

                    totPurchase = Convert.ToDouble(sList.Sum(x => x.PurchaseValue));
                    totDsicount = Convert.ToDouble(sList.Sum(x => x.DiscountAmount));
                    //  totProfit = Convert.ToDouble(sList.Sum(x => x.SaleValue - x.PurchaseValue - x.DiscountAmount));

                    i++;
                    xlWorkSheet.Cells[1][i] = "Total";
                    xlWorkSheet.Cells[2][i] = "";
                    xlWorkSheet.Cells[3][i] = "";
                    xlWorkSheet.Cells[4][i] = Convert.ToDouble(totSales).ToString(specifier);
                    xlWorkSheet.Cells[5][i] = Convert.ToDouble(totPurchase).ToString(specifier);
                    xlWorkSheet.Cells[6][i] = totDsicount.ToString(specifier);
                    xlWorkSheet.Cells[7][i] = totProfit.ToString(specifier);
                    xlWorkSheet.Cells[8][i] = totLoss.ToString(specifier);

                    double additionalDiscount = 0;

                    try
                    {
                        additionalDiscount = Convert.ToDouble(sales.Sum(x => x.OtherCharges1));
                    }
                    catch { }

                    i++;
                    xlWorkSheet.Cells[1][i] = "Additional Bill Discount";
                    xlWorkSheet.Cells[2][i] = "";
                    xlWorkSheet.Cells[3][i] = "";
                    xlWorkSheet.Cells[4][i] = "";
                    xlWorkSheet.Cells[5][i] = "";
                    xlWorkSheet.Cells[6][i] = additionalDiscount.ToString(specifier);
                    xlWorkSheet.Cells[7][i] = "";
                    xlWorkSheet.Cells[8][i] = "";

                    i++;
                    xlWorkSheet.Cells[1][i] = "Net Profit";
                    xlWorkSheet.Cells[2][i] = "";
                    xlWorkSheet.Cells[3][i] = "";
                    xlWorkSheet.Cells[4][i] = "";
                    xlWorkSheet.Cells[5][i] = "";
                    xlWorkSheet.Cells[6][i] = "";
                    xlWorkSheet.Cells[7][i] = (totProfit - additionalDiscount).ToString(specifier);
                    xlWorkSheet.Cells[8][i] = "";


                    //i++;


                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);

                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }


        public static string ExportGSTPurchases(string month, int year, List<Purchase> purList)
        {
            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    //string specifier = "#,0#.00#;(#,0#.00#)";

                    double cgstValue, sgstValue, igstValue, totTaxableAmount, totalAmount;

                    cgstValue = (double)purList.Sum(x => x.CGSTValue);
                    sgstValue = (double)purList.Sum(x => x.SGSTValue);
                    igstValue = (double)purList.Sum(x => x.IGSTValue);
                    totalAmount = (double)purList.Sum(x => x.InvoiceAmount);
                    totTaxableAmount = totalAmount - cgstValue - sgstValue - igstValue;
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    xlWorkSheet.Cells[1][1] = "Taxble Amount";
                    xlWorkSheet.Cells[1][2] = totTaxableAmount;
                    xlWorkSheet.Cells[2][1] = "CGST Value";
                    xlWorkSheet.Cells[2][2] = cgstValue;
                    xlWorkSheet.Cells[3][1] = "SGST Value";
                    xlWorkSheet.Cells[3][2] = sgstValue;
                    xlWorkSheet.Cells[4][1] = "IGST Value";
                    xlWorkSheet.Cells[4][2] = igstValue;
                    xlWorkSheet.Cells[5][1] = "Total Value";
                    xlWorkSheet.Cells[5][2] = totalAmount;
                    int count = purList.Count();
                    xlWorkSheet.Cells[6][1] = "Total Bills";
                    xlWorkSheet.Cells[6][2] = count;


                    int i = 6, j = 30;
                    xlWorkSheet.Cells[1][4] = "Invoice Date";
                    xlWorkSheet.Cells[2][4] = "Invoice No";
                    xlWorkSheet.Cells[3][4] = "Supplier Name";
                    xlWorkSheet.Cells[4][4] = "Supplier GSTIN";
                    xlWorkSheet.Cells[5][4] = "Item Description";
                    xlWorkSheet.Cells[6][4] = "HSN";
                    xlWorkSheet.Cells[7][4] = "Unit";
                    xlWorkSheet.Cells[8][4] = "Item Rate";
                    xlWorkSheet.Cells[9][4] = "Quantity";
                    xlWorkSheet.Cells[10][4] = "Item Taxable Value";
                    xlWorkSheet.Cells[11][4] = "CGST Rate";
                    xlWorkSheet.Cells[12][4] = "CGST Amount";
                    xlWorkSheet.Cells[13][4] = "SGST Rate";
                    xlWorkSheet.Cells[14][4] = "SGST Amount";
                    xlWorkSheet.Cells[15][4] = "IGST Rate";
                    xlWorkSheet.Cells[16][4] = "IGST Amount";
                    xlWorkSheet.Cells[17][4] = "Total Amount";

                    SAMSManager sm = new SAMSManager();
                    foreach (Purchase sd in purList)
                    {
                        List<PurchaseDetail> pdList = sm.GetPurchaseDetails(sd.PurchaseID).ToList();
                        foreach (var pd in pdList)
                        {
                            xlWorkSheet.Cells[1][i] = sd.InvoiceDate;
                            xlWorkSheet.Cells[2][i] = sd.InvoiceNumber;
                            xlWorkSheet.Cells[3][i] = sd.Ledger.LedgerName;
                            xlWorkSheet.Cells[4][i] = sd.Ledger.TIN;
                            xlWorkSheet.Cells[5][i] = pd.Product.ProductName;
                            xlWorkSheet.Cells[6][i] = pd.Product.HSN;
                            xlWorkSheet.Cells[7][i] = pd.Size;
                            xlWorkSheet.Cells[8][i] = pd.PurchasePrice;
                            xlWorkSheet.Cells[9][i] = pd.Quantity;
                            double cgst, sgst, igst, amount;
                            amount = (double)(pd.Amount == null ? pd.Quantity * pd.PurchasePrice : pd.Amount);
                            cgst = pd.CGSTValue == null ? 0 : (double)pd.CGSTValue;
                            sgst = pd.SGSTValue == null ? 0 : (double)pd.SGSTValue;
                            igst = pd.IGSTValue == null ? 0 : (double)pd.IGSTValue;
                            xlWorkSheet.Cells[10][i] = amount;
                            xlWorkSheet.Cells[11][i] = pd.CGST == null ? 0 : pd.CGST;
                            xlWorkSheet.Cells[12][i] = cgst;
                            xlWorkSheet.Cells[13][i] = pd.SGST == null ? 0 : pd.SGST;
                            xlWorkSheet.Cells[14][i] = sgst;
                            xlWorkSheet.Cells[15][i] = pd.IGST == null ? 0 : pd.IGST;
                            xlWorkSheet.Cells[16][i] = igst;
                            xlWorkSheet.Cells[17][i] = amount + cgst + sgst + igst;

                            i++;
                        }
                    }

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);

                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }


        public static string ExportGSTSalesB2B(string month, int year, List<Sale> saleList)
        {
            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    //string specifier = "#,0#.00#;(#,0#.00#)";

                    double cgstValue, sgstValue, igstValue, totTaxableAmount, totalAmount;


                    cgstValue = (double)saleList.Sum(x => x.CGSTValue);
                    sgstValue = (double)saleList.Sum(x => x.SGSTValue);
                    igstValue = (double)saleList.Sum(x => x.IGSTValue);
                    totTaxableAmount = (double)saleList.Sum(x => x.BillAmount);
                    totalAmount = totTaxableAmount + cgstValue + sgstValue + igstValue;
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    xlWorkSheet.Cells[1][1] = "Taxble Amount";
                    xlWorkSheet.Cells[1][2] = totTaxableAmount;
                    xlWorkSheet.Cells[2][1] = "CGST Value";
                    xlWorkSheet.Cells[2][2] = cgstValue;
                    xlWorkSheet.Cells[3][1] = "SGST Value";
                    xlWorkSheet.Cells[3][2] = sgstValue;
                    xlWorkSheet.Cells[4][1] = "IGST Value";
                    xlWorkSheet.Cells[4][2] = igstValue;
                    xlWorkSheet.Cells[5][1] = "Total Value";
                    xlWorkSheet.Cells[5][2] = totalAmount;
                    int count = saleList.Count();
                    xlWorkSheet.Cells[6][1] = "Total Bills";
                    xlWorkSheet.Cells[6][2] = count;


                    int i = 6, j = 30;
                    xlWorkSheet.Cells[1][4] = "Invoice Date";
                    xlWorkSheet.Cells[2][4] = "Invoice No";
                    xlWorkSheet.Cells[3][4] = "Customer Name";
                    xlWorkSheet.Cells[4][4] = "Customer GSTIN";
                    xlWorkSheet.Cells[5][4] = "Item Description";
                    xlWorkSheet.Cells[6][4] = "HSN";
                    xlWorkSheet.Cells[7][4] = "Unit";
                    xlWorkSheet.Cells[8][4] = "Item Rate";
                    xlWorkSheet.Cells[9][4] = "Quantity";
                    xlWorkSheet.Cells[10][4] = "Item Taxable Value";
                    xlWorkSheet.Cells[11][4] = "CGST Rate";
                    xlWorkSheet.Cells[12][4] = "CGST Amount";
                    xlWorkSheet.Cells[13][4] = "SGST Rate";
                    xlWorkSheet.Cells[14][4] = "SGST Amount";
                    xlWorkSheet.Cells[15][4] = "IGST Rate";
                    xlWorkSheet.Cells[16][4] = "IGST Amount";
                    xlWorkSheet.Cells[17][4] = "Total Amount";

                    SAMSManager sm = new SAMSManager();
                    foreach (Sale sd in saleList)
                    {
                        List<SaleDetail> pdList = sm.GetSaleDetails(sd.SalesID).ToList();
                        foreach (var pd in pdList)
                        {
                            xlWorkSheet.Cells[1][i] = sd.TransactionDate;
                            xlWorkSheet.Cells[2][i] = sd.BillNumberPrefix + "/" + sd.BillNumber;
                            xlWorkSheet.Cells[3][i] = sd.Ledger == null ? sd.CustomerName : sd.Ledger.LedgerName;
                            xlWorkSheet.Cells[4][i] = sd.Ledger == null ? "" : sd.Ledger.TIN;
                            xlWorkSheet.Cells[5][i] = pd.Product.ProductName;
                            xlWorkSheet.Cells[6][i] = pd.Product.HSN;
                            xlWorkSheet.Cells[7][i] = pd.Size;
                            xlWorkSheet.Cells[8][i] = pd.SalePrice;
                            xlWorkSheet.Cells[9][i] = pd.Quantity;
                            double cgst, sgst, igst, amount;
                            amount = Convert.ToDouble(pd.Quantity * pd.SalePrice);
                            cgst = pd.CGSTValue == null ? 0 : (double)pd.CGSTValue;
                            sgst = pd.SGSTValue == null ? 0 : (double)pd.SGSTValue;
                            igst = pd.IGSTValue == null ? 0 : (double)pd.IGSTValue;
                            xlWorkSheet.Cells[10][i] = amount;
                            xlWorkSheet.Cells[11][i] = pd.CGST == null ? 0 : pd.CGST;
                            xlWorkSheet.Cells[12][i] = cgst;
                            xlWorkSheet.Cells[13][i] = pd.SGST == null ? 0 : pd.SGST;
                            xlWorkSheet.Cells[14][i] = sgst;
                            xlWorkSheet.Cells[15][i] = pd.IGST == null ? 0 : pd.IGST;
                            xlWorkSheet.Cells[16][i] = igst;
                            xlWorkSheet.Cells[17][i] = amount + cgst + sgst + igst;

                            i++;
                        }
                    }

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);

                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }



        public static string ExportGSTSalesB2C(string month, int year, List<Sale> saleList)
        {
            try
            {
                string filename = "export.xls";
                Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
                dlg.DefaultExt = ".XLS";
                dlg.Filter = "XLSFiles|*.XLS";
                if (dlg.ShowDialog() == true)
                {
                    filename = dlg.FileName;

                    Excel.Application xlApp;
                    Excel.Workbook xlWorkBook;
                    Excel.Worksheet xlWorkSheet;
                    Object misValue = System.Reflection.Missing.Value;
                    xlApp = new Excel.Application();
                    xlWorkBook = xlApp.Workbooks.Add(misValue);
                    //string specifier = "#,0#.00#;(#,0#.00#)";

                    double cgstValue, sgstValue, igstValue, totTaxableAmount, totalAmount;

                    cgstValue = (double)saleList.Sum(x => x.CGSTValue);
                    sgstValue = (double)saleList.Sum(x => x.SGSTValue);
                    igstValue = (double)saleList.Sum(x => x.IGSTValue);
                    totTaxableAmount = (double)saleList.Sum(x => x.BillAmount);
                    totalAmount = totTaxableAmount + cgstValue + sgstValue + igstValue;
                    xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];
                    xlWorkSheet.Cells[1][1] = "Taxble Amount";
                    xlWorkSheet.Cells[1][2] = totTaxableAmount;
                    xlWorkSheet.Cells[2][1] = "CGST Value";
                    xlWorkSheet.Cells[2][2] = cgstValue;
                    xlWorkSheet.Cells[3][1] = "SGST Value";
                    xlWorkSheet.Cells[3][2] = sgstValue;
                    xlWorkSheet.Cells[4][1] = "IGST Value";
                    xlWorkSheet.Cells[4][2] = igstValue;
                    xlWorkSheet.Cells[5][1] = "Total Value";
                    xlWorkSheet.Cells[5][2] = totalAmount;
                    int count = saleList.Count();
                    xlWorkSheet.Cells[6][1] = "Total Bills";
                    xlWorkSheet.Cells[6][2] = count;


                    int i = 6, j = 30;
                    xlWorkSheet.Cells[1][4] = "Invoice Date";
                    xlWorkSheet.Cells[2][4] = "Invoice No";
                    xlWorkSheet.Cells[3][4] = "Customer Name";
                    xlWorkSheet.Cells[4][4] = "Customer GSTIN";
                    xlWorkSheet.Cells[5][4] = "Item Description";
                    xlWorkSheet.Cells[6][4] = "HSN";
                    xlWorkSheet.Cells[7][4] = "Unit";
                    xlWorkSheet.Cells[8][4] = "Item Rate";
                    xlWorkSheet.Cells[9][4] = "Quantity";
                    xlWorkSheet.Cells[10][4] = "Item Taxable Value";
                    xlWorkSheet.Cells[11][4] = "CGST Rate";
                    xlWorkSheet.Cells[12][4] = "CGST Amount";
                    xlWorkSheet.Cells[13][4] = "SGST Rate";
                    xlWorkSheet.Cells[14][4] = "SGST Amount";
                    xlWorkSheet.Cells[15][4] = "IGST Rate";
                    xlWorkSheet.Cells[16][4] = "IGST Amount";
                    xlWorkSheet.Cells[17][4] = "Total Amount";

                    SAMSManager sm = new SAMSManager();
                    foreach (Sale sd in saleList)
                    {
                        List<SaleDetail> pdList = sm.GetSaleDetails(sd.SalesID).ToList();
                        foreach (var pd in pdList)
                        {
                            xlWorkSheet.Cells[1][i] = sd.TransactionDate;
                            xlWorkSheet.Cells[2][i] = sd.BillNumberPrefix + "/" + sd.BillNumber;
                            xlWorkSheet.Cells[3][i] = sd.Ledger == null ? sd.CustomerName : sd.Ledger.LedgerName;
                            xlWorkSheet.Cells[4][i] = sd.Ledger == null ? "" : sd.Ledger.TIN;
                            xlWorkSheet.Cells[5][i] = pd.Product.ProductName;
                            xlWorkSheet.Cells[6][i] = pd.Product.HSN;
                            xlWorkSheet.Cells[7][i] = pd.Size;
                            xlWorkSheet.Cells[8][i] = pd.SalePrice;
                            xlWorkSheet.Cells[9][i] = pd.Quantity;
                            double cgst, sgst, igst, amount;
                            amount = Convert.ToDouble(pd.Quantity * pd.SalePrice);
                            cgst = pd.CGSTValue == null ? 0 : (double)pd.CGSTValue;
                            sgst = pd.SGSTValue == null ? 0 : (double)pd.SGSTValue;
                            igst = pd.IGSTValue == null ? 0 : (double)pd.IGSTValue;
                            xlWorkSheet.Cells[10][i] = amount;
                            xlWorkSheet.Cells[11][i] = pd.CGST == null ? 0 : pd.CGST;
                            xlWorkSheet.Cells[12][i] = cgst;
                            xlWorkSheet.Cells[13][i] = pd.SGST == null ? 0 : pd.SGST;
                            xlWorkSheet.Cells[14][i] = sgst;
                            xlWorkSheet.Cells[15][i] = pd.IGST == null ? 0 : pd.IGST;
                            xlWorkSheet.Cells[16][i] = igst;
                            xlWorkSheet.Cells[17][i] = amount + cgst + sgst + igst;

                            i++;
                        }
                    }

                    xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[i, j]].EntireColumn.AutoFit();
                    xlWorkBook.SaveAs(filename, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    xlApp.Quit();
                    ReleaseObject(xlWorkSheet);
                    ReleaseObject(xlWorkBook);
                    ReleaseObject(xlApp);

                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Data exported successfully";
        }

        private static void ReleaseObject(Object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception)
            {
                obj = null;
            }
            finally
            {
                GC.Collect();
            }
        }
    }
}
