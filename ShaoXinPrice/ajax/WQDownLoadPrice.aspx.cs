using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Net;
using System.Net.Http;
using System.Collections;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
public partial class ajax_WQDownLoadPrice : Page_Base
{
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageResponse response = new MessageResponse();
        try
        {
            response.msg = "文件下载成功";
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet1");
            #region 获取数据
            string sqlbom = "select a.*,b.cInvCode,b.free1 from sfc_proutingdetail a " +
                "left join (select sfc_prouting.PRoutingId,Inventory.cInvCode,bas_part.free1 " +
                "from sfc_prouting with (nolock) " +
                "inner join sfc_proutingpart with (nolock) on sfc_prouting.PRoutingId = sfc_proutingpart.PRoutingId " +
                "inner join bas_part with (nolock) on sfc_proutingpart.PartId = bas_part.PartId " +
                "inner join Inventory with (nolock) on bas_part.InvCode = Inventory.cInvCode where sfc_prouting.Status = 3) b on a.PRoutingId = b.PRoutingId";
            DataTable Dtbom = Gettablebysql(sqlbom);
            string sql0 = "select a.bomid,a.DInvCode,a.DInvName,a.DInvFree_1 as DFree1,b.InvCode,b.InvName,b.InvFree_1 as Free1,0 as sort,0.00 as price1,0.00 as price2,GETDATE() as createDate from v_bom_detail a left join v_bom_head b on a.bomid = b.bomid";//InvFree_1  DInvFree_1
            DataTable Dt = Gettablebysql(sql0);
            DataTable Dts = Dt.Clone();
            Dts.Columns["InvCode"].ReadOnly = false;
            Dts.Columns["InvName"].ReadOnly = false;
            Dts.Columns["Free1"].ReadOnly = false;
            Dts.Columns["sort"].ReadOnly = false;
            Dts.Columns["price1"].ReadOnly = false;
            Dts.Columns["price2"].ReadOnly = false;
            Dts.Columns["createDate"].ReadOnly = false;
            //父级+子集
            Dictionary<string, string> flist = new Dictionary<string, string>();
            Dictionary<string, string> flist2 = new Dictionary<string, string>();
            Dictionary<string, string> flist3 = new Dictionary<string, string>();
            Dictionary<string, string> flist4 = new Dictionary<string, string>();
            //子集+父级
            Dictionary<string, string> zlist = new Dictionary<string, string>();
            Dictionary<string, string> zlist2 = new Dictionary<string, string>();
            foreach (DataRow item in Dt.Rows)
            {
                string pp = "";
                string pp2 = "";
                if (!flist.TryGetValue(item["InvCode"].ToString() + "|" + item["Free1"].ToString(), out pp))
                {
                    flist[item["InvCode"].ToString() + "|" + item["Free1"].ToString()] = item["DInvCode"].ToString() + "|" + item["DFree1"].ToString();
                    flist2[item["InvCode"].ToString() + "|" + item["Free1"].ToString()] = item["InvName"].ToString();
                    flist3[item["InvCode"].ToString() + "|" + item["Free1"].ToString()] = item["DInvCode"].ToString();
                    flist4[item["InvCode"].ToString() + "|" + item["Free1"].ToString()] = item["DFree1"].ToString();
                }
                if (!zlist.TryGetValue(item["DInvCode"].ToString() + "|" + item["DFree1"].ToString(), out pp2))
                {
                    zlist[item["DInvCode"].ToString() + "|" + item["DFree1"].ToString()] = item["InvCode"].ToString();
                    zlist[item["DInvCode"].ToString() + "|" + item["DFree1"].ToString()] = item["DInvName"].ToString();
                }
            }
            string sql2 = "select * from T_Price where status = 0";
            DataTable Dt2 = Gettablebysql2(sql2);
            Dictionary<string, string> plist1 = new Dictionary<string, string>();
            Dictionary<string, string> plist2 = new Dictionary<string, string>();
            Dictionary<string, string> dlist = new Dictionary<string, string>();
            foreach (DataRow item in Dt2.Rows)
            {
                plist1[item["inventoryCode"].ToString() + "|" + item["free1"].ToString() + "|" + item["inventoryName"].ToString()] = item["price1"].ToString();
                plist2[item["inventoryCode"].ToString() + "|" + item["free1"].ToString() + "|" + item["inventoryName"].ToString()] = item["price2"].ToString();
                dlist[item["inventoryCode"].ToString() + "|" + item["free1"].ToString() + "|" + item["inventoryName"].ToString()] = item["createDate"].ToString();
            }
            string sql1 = "select distinct SUBSTRING(InvCode, CHARINDEX('/', InvCode) + 1, LEN(InvCode))+'|'+InvFree_1 as InvCode from v_bom_head";
            DataTable Dt1 = Gettablebysql(sql1);
            //Dictionary<string, string> alist = new Dictionary<string, string>();

            foreach (DataRow item in Dt1.Rows)
            {
                //string pp = "";
                //if (!alist.TryGetValue(item["InvCode"].ToString(), out pp))
                //{
                //    alist[item["InvCode"].ToString()] = item["InvCode"].ToString();
                //}

                //过滤获取该产品所有工序产品
                
                //DataRow[] rows = Dt.Select(" (InvCode+'|'+Free1) like '%" + item["InvCode"] + "'"); 
                DataRow[] rows = Dt.Select(" (InvCode + '|' + Free1) like '%" + item["InvCode"].ToString().Replace("*", "[*]").Replace("#", "[#]") + "'");
                //获取最顶层产品
                string topcode = "";
                string topinv = "";
                string topfree1 = "";
                foreach (DataRow items in rows)
                {
                    string p = "";
                    if (!zlist.TryGetValue(items["InvCode"].ToString() + "|" + items["Free1"].ToString(), out p))
                    {
                        topcode = items["InvCode"].ToString() + "|" + items["Free1"].ToString();
                        topinv = items["InvCode"].ToString();
                        topfree1 = items["Free1"].ToString();
                    }
                }
                
                string pp = "";
                int i = 1;
                if (flist2.TryGetValue(topcode, out pp))
                {
                    DataRow[] rows2 = Dtbom.Select(" cInvCode = '" + topinv + "' and free1 = '" + topfree1 + "' ", " OpSeq DESC ");
                    foreach (DataRow itemb in rows2)
                    {
                        DataRow items = Dts.NewRow();
                        items["bomid"] = "1";
                        items["DInvCode"] = "1";
                        items["DInvName"] = "1";
                        items["InvCode"] = topinv;
                        items["InvName"] = itemb["Description"];
                        items["Free1"] = topfree1;
                        items["sort"] = i;
                        items["createDate"] = DBNull.Value;
                        string p1 = "0";
                        string p2 = "0";
                        string p3 = "";
                        if (plist1.TryGetValue(topcode + "|" + itemb["Description"], out p1))
                        {
                            items["price1"] = p1;
                        }
                        else
                        {
                            items["price1"] = "0";
                        }
                        if (plist2.TryGetValue(topcode + "|" + itemb["Description"], out p2))
                        {
                            items["price2"] = p2;
                        }
                        else
                        {
                            items["price2"] = "0";
                        }
                        if (dlist.TryGetValue(topcode + "|" + itemb["Description"], out p3))
                        {
                            items["createDate"] = p3;
                        }
                        else
                        {
                            items["createDate"] = "1999-01-01";
                        }

                        Dts.Rows.Add(items);
                        i++;
                    }


                    string p = "";
                    if (flist.TryGetValue(topcode, out p))
                    {
                        DataTable rtable = Dts.Clone();
                        //如果有子集 父件的子集，父件的名称 所有工序 子件编号 排序号
                        DataTable rlist = getson(flist, flist2, flist3, flist4, plist1, plist2, dlist, rows, topcode, i, Dts, rtable, Dtbom);
                        foreach (DataRow ritem in rlist.Rows)
                        {
                            Dts.ImportRow(ritem);
                        }
                    }
                    //i++;
                }
            }
            #endregion
            int rownum = 1;
            IRow row0 = sheet.CreateRow(0);
            ICell cells = row0.CreateCell(0);
            cells.SetCellValue("存货编号");
            ICell cells2 = row0.CreateCell(1);
            cells2.SetCellValue("存货名称");
            ICell cells3 = row0.CreateCell(2);
            cells3.SetCellValue("项目等级");
            ICell cells4 = row0.CreateCell(3);
            cells4.SetCellValue("计件单价");
            ICell cells5 = row0.CreateCell(4);
            cells5.SetCellValue("计时单价");
            ICell cells6 = row0.CreateCell(5);
            cells6.SetCellValue("生效时间");
            foreach (DataRow item in Dts.Rows) {
                IRow row = sheet.CreateRow(rownum);
                ICell cell = row.CreateCell(0);
                cell.SetCellValue(item["InvCode"].ToString());
                ICell cell2 = row.CreateCell(1);
                cell2.SetCellValue(item["InvName"].ToString());
                ICell cell3 = row.CreateCell(2);
                cell3.SetCellValue(item["Free1"].ToString());
                ICell cell4 = row.CreateCell(3);
                cell4.SetCellValue(item["price1"].ToString());
                ICell cell5 = row.CreateCell(4);
                cell5.SetCellValue(item["price2"].ToString());
                ICell cell6 = row.CreateCell(5);
                cell6.SetCellValue(item["createDate"].ToString());
                //cell6.SetCellValue(DateTime.Now.Year+"/"+DateTime.Now.Month + "/"+ DateTime.Now.Day );
                rownum++;
            }
            string fname = "工价导出"+DateTime.Now.ToLongDateString()+".xlsx";
            string relativePath = "images\\"+ fname;
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            using (FileStream stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(stream);
            }
            workbook.Close();
            response.msg = fname;

        }
        catch (Exception ex)
        {
            response.msg = "文件下载失败" + ex.ToString();
            response.code = 1;
        }

        ResponseWriteJson(response);
    }
    private DataTable getson(Dictionary<string, string> flist, Dictionary<string, string> flist2, Dictionary<string, string> flist3, Dictionary<string, string> flist4, Dictionary<string, string> plist1, Dictionary<string, string> plist2, Dictionary<string, string> dlist, DataRow[] dt, string invcode, int i, DataTable Dts, DataTable rtable, DataTable Dtbom)
    {
        string p = "";
        string ps1 = "";
        string ps2 = "";

        flist2.TryGetValue(invcode, out p);
        flist3.TryGetValue(invcode, out ps1);
        flist4.TryGetValue(invcode, out ps2);
        DataRow[] rows2 = Dtbom.Select(" cInvCode = '" + ps1 + "' and free1 = '" + ps2 + "' ", " OpSeq DESC ");
        string pp = "";
        if (flist.TryGetValue(invcode, out pp))
        {
            foreach (DataRow itemb in rows2)
            {
                DataRow items = rtable.NewRow();
                items["bomid"] = "1";
                items["DInvCode"] = "1";
                items["DInvName"] = "1";
                items["InvCode"] = ps1;
                items["InvName"] = itemb["Description"];
                items["Free1"] = ps2;
                items["sort"] = i;
                items["createDate"] = DBNull.Value;
                string p1 = "0";
                string p2 = "0";
                string p3 = null;
                if (plist1.TryGetValue(pp + "|" + itemb["Description"], out p1))
                {
                    items["price1"] = p1;
                }
                else
                {
                    items["price1"] = "0";
                }
                if (plist2.TryGetValue(pp + "|" + itemb["Description"], out p2))
                {
                    items["price2"] = p2;
                }
                else
                {
                    items["price2"] = "0";
                }
                if (dlist.TryGetValue(pp + "|" + itemb["Description"], out p3))
                {
                    items["createDate"] = p3;
                }
                else
                {
                    items["createDate"] = "1999-01-01";
                }
                rtable.Rows.Add(items);
                i++;
            }

            //如果有子集 父件的子集，父件的名称 所有工序 子件编号 排序号
            DataTable rlist = getson(flist, flist2, flist3, flist4, plist1, plist2, dlist, dt, pp, i, Dts, rtable, Dtbom);
            return rlist;
        }
        else
        {
            return rtable;
        }

        //string pp = "";
        //if (flist.TryGetValue(invcode, out pp))
        //{
        //    rtable.Rows.Add(items);
        //    //如果有子集 父件的子集，父件的名称 所有工序 子件编号 排序号
        //    DataTable rlist = getson(flist, flist2, flist3, flist4, plist1, plist2,dlist, dt, pp, i, Dts, rtable,Dtbom);
        //    return rlist;
        //}
        //else
        //{
        //    return rtable;
        //}


    }
}