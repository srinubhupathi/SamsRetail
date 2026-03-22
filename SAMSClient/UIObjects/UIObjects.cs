using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SAMSData; 
namespace SAMSClient
{

    class PurchseDetailsView:PurchaseDetail 
    {
        public int Sno { get; set; }        
        public string ProductName { get; set; }
        public string GroupName { get; set; }
        public double Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        
    }

public  class SaleDetailsView : SaleDetail 
    {
        public int Sno { get; set; }
        //public string ProductName { get; set; }
        public double Amount { get; set; }
        public string BarCode { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string HSN { get; set; }
        public int billNo { get; set; }     
        public string SaleCategory { get; set; }
    }

    class ReturnSaleDetailsView : ReturnSaleDetail
    {
        public int Sno { get; set; }
        //public string ProductName { get; set; }
        public double Amount { get; set; }
        public string BarCode { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string HSN { get; set; }

    }

    public class StockSaleDetails
 {
     public int Sno { get; set; }
     public int ProductID { get; set; }
     public string ProductName { get; set; }
     public string Model { get; set; }
     public string Size { get; set; }
     public double? Quantity { get; set; }     
     public double? SalePrice { get; set; }
     public double? Amount { get; set; }
     public double? Discount { get; set; }
     public double? Netamount { get; set; }
     public double? MRP { get; set; }
 }

    class ProdcutGroupView 
    {
        public int ProductGroupID { get; set; }
        public string GroupName { get; set; }
        
    }

    class BarCodeItem
    {        
        public string CodeName { get; set; }
        public string CodeText { get; set; }
        public double  PrintCount { get; set; }
        public string Line2 { get; set; }
        public string Line3 { get; set; }
    }

    class ProductStockDetails
    {
        public int Sno { get; set; }
        public int ProductID { get; set; }
        public string ProdcutName { get; set; }
        public string Model { get; set; }
        public string Size { get; set; }
        public double? OB { get; set; }
        public double? Purchase { get; set; }
        public double? Return { get; set; }
        public double? Sale { get; set; }
        public double? Balance { get; set; }
        public double? MRP { get; set; }
        public double? PurchasePrice { get; set; }
        public double? StockValue { get; set; }
    }

    public class AccessoriesList
    {
        public bool Selected { get; set; }
        public string Description { get; set; }
    }

    public class SaleView : Sale
    {
        public bool? MarkSelect { get; set; }
        public double Profit { get; set; }
        public double PurchaseAmount { get; set; }
    }

    public class ReturnSaleView : ReturnSale
    {
        public bool? MarkSelect { get; set; }
        public double Profit { get; set; }
        public double PurchaseAmount { get; set; }
    }


}
