using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12.ExternalCommands
{
    [Transaction(TransactionMode.Manual)]
    public class BocTachKhoiLuongCommand:IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, Autodesk.Revit.DB.ElementSet elements)
        {
            try
            {
                // Your command logic goes here
                //  TaskDialog.Show("Bóc tách khối lượng", "Chức năng bóc tách khối lượng đang được phát triển.");
                BocTachKLView viewBoctach=new BocTachKLView();
                viewBoctach.Show();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
