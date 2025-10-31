
using System.IO;
using System.Linq;
using Npoi.Mapper;
using Npoi.Mapper.Attributes;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using SpreadsheetHelper;  
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Spreadsheet;
using SpreadsheetLight;

public class TableHandler
{

    public SLDocument importCashflowFromExcel(string filePath)
    {
        SLDocument sl = new SLDocument(filePath, "Cash Flow");
        return sl;
    }

    public SLDocument addAsset(SLDocument doc, Asset asset)
    {
        int lastRow = doc.GetWorksheetStatistics().EndRowIndex + 1; 
        doc.InsertRow(lastRow, 1);

        doc.SetCellValue(lastRow, 1, asset.Sn);
        doc.SetCellValue(lastRow, 2, asset.Description);
        doc.SetCellValue(lastRow, 3, asset.YearOfPurchase);
        doc.SetCellValue(lastRow, 4, asset.Quantity);
        doc.SetCellValue(lastRow, 5, asset.UnitPrice); 
        doc.SetCellValue(lastRow, 6, asset.Total); 

        for (int i = 0; i < asset.NBV.Count; i++)
        {
            doc.SetCellValue(lastRow, 7 + i, asset.NBV[i]);
        }

        return doc;
    }
    
    public SLDocument importAssetsFromExcel(string filePath)
    {
        SLDocument sl = new SLDocument(filePath, "Assets");  
        return sl;
    } 
    
    public void exportToExcel(SLDocument doc, string filePath)
    {  
        doc.SaveAs(filePath);
    }
}
