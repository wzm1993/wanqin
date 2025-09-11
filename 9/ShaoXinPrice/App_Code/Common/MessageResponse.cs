using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// MessageResponse 的摘要说明
/// </summary>
public class MessageResponse
{
    public string msg { get; set; }
    public object data { get; set; }
    public object totalRow { get; set; }
    public int count { get; set; }
    public int code { get; set; }
}
    