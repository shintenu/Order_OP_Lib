using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotWorkHoursByWorkOrderIdsHandlerShell 
    {
        /// <summary>
        /// 根据流转卡分配工时
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private AllotWorkHoursByWorkOrderIds.Response AllotWorkHoursByWorkOrderIdsHandler(AllotWorkHoursByWorkOrderIds command)
        {
            try
            {
                //完工确认修改流转卡状态
                var workOrders = platform.Query<IWorkOrder>().Include("Facets").Where(o => command.Ids.Contains(o.Id)).ToList();

                var time = DateTime.Now;
                //根据流转卡查询WorkOrderOperation
                var operations = platform.Query<IWorkOrderOperation>().Where(o => command.Ids.Contains(o.WorkOrder.Id));
                //添加工时记录
                List<IWorkHoursRecord> records = new List<IWorkHoursRecord>();
                foreach (var wo in workOrders)
                {
                    //查询流转卡扩展字段
                    var readFacet = wo.Facets.OfType<IFlowCardFct>().SingleOrDefault();
                    //创建工时记录表
                    var record = platform.Create<IWorkHoursRecord>();
                    record.FlowCard_Id = wo.Id;
                    //分割成员信息
                    var users = readFacet.Users.Split(',').ToList();
                    foreach (var user in users)
                    {
                        record.FlowCardOperator = user;
                        record.WorkHours = users.Count != 0 ? readFacet.WorkHours / users.Count : null;
                        if (time.Month == 12 && time.Day >= 25)
                        {
                            record.Year = time.Year + 1;
                            record.Month = 1;
                        }
                        else
                        {
                            record.Year = time.Year;
                            record.Month = time.Day >= 25 ? time.Month + 1 : time.Month;
                        }
                        //record.Year = time.Year;
                        //record.Month = time.Day >= 14 ? time.Month + 1 : time.Month;
                        records.Add(record);
                    }
                }
                platform.BulkInsert(records, new BulkOptions());
                //响应
                return new AllotWorkHoursByWorkOrderIds.Response() { };
            }
            catch (Exception ex)
            {
                return new AllotWorkHoursByWorkOrderIds.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };

            }
        }
    }
}
