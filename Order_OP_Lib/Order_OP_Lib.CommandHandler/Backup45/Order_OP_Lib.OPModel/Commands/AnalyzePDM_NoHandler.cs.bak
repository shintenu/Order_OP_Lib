using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AnalyzePDM_NoHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private AnalyzePDM_No.Response AnalyzePDM_NoHandler(AnalyzePDM_No command)
        {
            try
            {
                string result = string.Empty;
                List<string> results = new List<string>();

                string 大类码 = string.Empty;
                string 大类别 = string.Empty;
                string 小类别 = string.Empty;

                string 中类码 = string.Empty;
                string 特征代号1 = string.Empty;
                string 特征代号2 = string.Empty;

                string 小类码 = string.Empty;
                string 直径代号1 = string.Empty;
                string 直径代号2 = string.Empty;
                string 状态代号 = string.Empty;

                string 流水码 = string.Empty;
                string 流水码1 = string.Empty;
                string 流水码2 = string.Empty;
                string 流水码3 = string.Empty;
                string 流水码4 = string.Empty;

                if (!string.IsNullOrEmpty(command.PDM_No))
                {
                    int count = command.PDM_No.Length - command.PDM_No.Replace(".", "").Length;

                    char[] characters = command.PDM_No.ToCharArray();


                    for (int i = 0; i < characters.Length; i++)
                    {
                        if (i == 0) { 大类别 = characters[i].ToString(); continue; }
                        if (i == 1) { 小类别 = characters[i].ToString(); continue; }
                        if (i == 2) { 特征代号1 = characters[i].ToString(); continue; }
                        if (i == 3) { 特征代号2 = characters[i].ToString(); continue; }

                        if (i == 4) continue;//“.”

                        if (i == 5) { 直径代号1 = characters[i].ToString(); continue; }
                        if (i == 6) { 直径代号2 = characters[i].ToString(); continue; }
                        if (i == 7) { 状态代号 = characters[i].ToString(); continue; }

                        if (i == 8) continue;//“.”

                        if (i == 9) { 流水码1 = characters[i].ToString(); continue; };
                        if (i == 10) { 流水码2 = characters[i].ToString(); continue; };
                        if (i == 11) { 流水码3 = characters[i].ToString(); continue; };
                        if (i == 12) { 流水码4 = characters[i].ToString(); continue; };
                    }

                    if (大类别 == "6")
                    {
                        results.Add("钻具");

                        switch (小类别)
                        {
                            case "1":
                                results.Add("外平钻杆");
                                break;
                            case "2":
                                results.Add("螺旋钻杆");
                                break;
                            case "3":
                                results.Add("随钻测量钻杆");
                                break;
                            case "4":
                                results.Add("三棱钻杆");
                                break;
                            case "5":
                                results.Add("地质钻杆");
                                break;
                            case "6":
                                results.Add("配套钻具");
                                break;
                            case "7":
                                results.Add("双壁钻杆");
                                break;
                            case "8":
                                results.Add("无磁钻杆");
                                break;
                            default:
                                results.Add("n/a");
                                break;
                        }
                    }
                    else if (大类别 == "7")
                    {
                        results.Add("钻头");

                        switch (小类别)
                        {
                            case "1":
                                results.Add("复合片不取芯钻头");
                                break;
                            case "2":
                                results.Add("复合片取芯钻头");
                                break;
                            case "3":
                                results.Add("复合片扩孔钻头");
                                break;
                            case "4":
                                results.Add("金刚石钻头");
                                break;
                            case "5":
                                results.Add("合金钻头");
                                break;
                            case "6":
                                results.Add("锚杆钻头");
                                break;
                            case "7":
                                results.Add("煤层气及工程钻头");
                                break;
                            case "8":
                                results.Add("其他");
                                break;
                            default:
                                results.Add("n/a");
                                break;
                        }
                    }
                    else
                    {
                        results.Add("n/a");
                    }

                    result = string.Join("|", results.ToArray());
                }

                //响应
                return new AnalyzePDM_No.Response() { Result = result };
            }
            catch (Exception ex)
            {
                //响应
                return new AnalyzePDM_No.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
