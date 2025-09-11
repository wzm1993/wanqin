using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MakeIn : System.Web.UI.Page
{
    string inventoryID;
    string batch;
    string ids;
    protected void Page_Load(object sender, EventArgs e)
    {
        inventoryID = Request["inventoryID"] == null ? "0" : Request["inventoryID"];
        batch = Request["batch"] == null ? "0" : Request["batch"];
        ids = Request["ids"] == null ? "0" : Request["ids"];
    }
    public string GetinventoryID()
    {
        return inventoryID;
    }
    public string Getbatch()
    {
        return batch;
    }
    public string Getids()
    {
        return ids;
    }
}