using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.SDK.Diagnostics.Tracing;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Commands;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Types;
using Siemens.SimaticIT.U4DM.MasterData.FB_MS_BOP.MSModel.DataModel.ProjectionModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;
using System.Threading.Tasks;
using Siemens.SimaticIT.U4DM.RD.FB.ReferenceData.ConfigKey.RFModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.UADM.MasterData.FB_MS_MAT.MSModel.DataModel.ProjectionModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateWorkOrderAsFlowCardsFromAsPlannedBOPHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateWorkOrderAsFlowCardsFromAsPlannedBOP.Response CreateWorkOrderAsFlowCardsFromAsPlannedBOPHandler(CreateWorkOrderAsFlowCardsFromAsPlannedBOP command)
        {
            ITracer tracer = platform.Tracer;
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var asPlannedBOP = platform.ProjectionQuery<IAsPlannedBOP>().Include("Processes").Where(o => o.BaselineUId == command.BaselineUId).FirstOrDefault();

                List<Task<CreateWorkOrdersFromAsPlannedBOP.Response>> taskList = new List<Task<CreateWorkOrdersFromAsPlannedBOP.Response>>();

                var qty = command.Qty.HasValue ? command.Qty : 1;
                var process = asPlannedBOP.Processes.First();

                for (int i = 0; i < qty; i++)
                {
                    var asPlannedWorkOrder = new AsPlannedWorkOrder
                    {
                        ProcessId = process.Id,
                        WorkOrderNId = NumberHelper.GenerateNumber(platform, platform.Create<IWorkOrder>())
                    };

                    var cmd = new CreateWorkOrdersFromAsPlannedBOP
                    {
                        BaselineUId = command.BaselineUId,
                        ProductionTypeNId = command.ProductionTypeNId,
                        WorkOrdersData = new List<AsPlannedWorkOrder>() { asPlannedWorkOrder },
                        ERPOrder = command.ERPOrder,
                        Plant = command.Plant
                    };

                    taskList.Add(platform.SendCommand<CreateWorkOrdersFromAsPlannedBOP, CreateWorkOrdersFromAsPlannedBOP.Response>(cmd));
                }

                Task.WaitAll(taskList.ToArray());

                List<Guid> ids = new List<Guid>();

                foreach (var task in taskList)
                {

                    if (!task.Result.Succeeded)
                        throw new Exception("调用平台添加工作订单(按计划)失败！" + task.Result.Error.ErrorMessage);

                    ids.AddRange(task.Result.Ids);
                }

                var wos = platform.Query<IWorkOrder>().Include("Facets").Where(x => ids.Contains(x.Id)).ToList();

                var dm_material = platform.ProjectionQuery<IDM_Material>().Include("Material").Where(o => o.Id == process.FinalMaterialId).FirstOrDefault();
                var key_name = "WorkHours_" + dm_material.Material.NId;
                var config = platform.ProjectionQuery<IConfigurationKey>().Where(o => o.NId == key_name).FirstOrDefault();

                if (config == null)
                    throw new Exception("物料 <" + dm_material.Material.NId + "> 尚未配置标准工时！");

                decimal workHours = Convert.ToDecimal(config.Val);

                foreach (var wo in wos)
                {
                    var readFacet = wo.Facets.OfType<IFlowCardFct>().SingleOrDefault();

                    if (readFacet == null)
                    {
                        var createFlowCardFct = platform.Create<IFlowCardFct>();

                        createFlowCardFct.TeamNId = command.TeamNId;
                        createFlowCardFct.PlanWorkOrderId = command.PlanWorkOrderId;
                        createFlowCardFct.Creator = CurrentUser.Name;
                        createFlowCardFct.Users = command.Users;
                        createFlowCardFct.WorkHours = workHours;

                        wo.Facets.Add(createFlowCardFct);
                    }
                    else
                    {
                        readFacet.TeamNId = command.TeamNId;
                        readFacet.PlanWorkOrderId = command.PlanWorkOrderId;
                        readFacet.Creator = CurrentUser.Name;
                        readFacet.Users = command.Users;
                        readFacet.WorkHours = workHours;
                    }
                }
                if (wos.Count > 10)
                {
                    platform.BulkImport(wos, new BulkImportOptions());
                }
                else
                {
                    wos.ForEach(wo => platform.Submit(wo));
                }

                //响应
                return new CreateWorkOrderAsFlowCardsFromAsPlannedBOP.Response() { Ids = ids };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateWorkOrderAsFlowCardsFromAsPlannedBOP.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
