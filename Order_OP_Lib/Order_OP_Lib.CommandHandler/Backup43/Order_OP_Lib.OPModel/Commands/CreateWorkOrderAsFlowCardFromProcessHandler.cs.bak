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
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateWorkOrderAsFlowCardFromProcessHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateWorkOrderAsFlowCardFromProcess.Response CreateWorkOrderAsFlowCardFromProcessHandler(CreateWorkOrderAsFlowCardFromProcess command)
        {
            ITracer tracer = platform.Tracer;
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var createWorkOrderFromProcessInstance = new CreateWorkOrderFromProcess
                {
                    NId = NumberHelper.GenerateNumber(platform, platform.Create<IWorkOrder>()),
                    BatchId = command.BatchId,
                    ProcessId = command.ProcessId,
                    ProductionTypeNId = command.ProductionTypeNId,
                    Quantity = command.Quantity,
                    DueDate = command.DueDate,
                    EstimatedEndTime = command.EstimatedEndTime,
                    EstimatedStartTime = command.EstimatedStartTime,
                    Priority = command.Priority,
                    ERPOrder = command.ERPOrder,
                    AsPlannedId = command.AsPlannedId,
                    Plant = command.Plant,
                    FinalMaterialId = command.FinalMaterialId
                };

                var resp = platform.CallCommand<CreateWorkOrderFromProcess, CreateWorkOrderFromProcess.Response>(createWorkOrderFromProcessInstance);
                if (!resp.Succeeded)
                    throw new Exception("调用平台添加工作订单(按工艺)失败！" + resp.Error.ErrorMessage);

                var wo = platform.Query<IWorkOrder>().Include("Facets").SingleOrDefault(x => x.Id == resp.Id);

                var readFacet = wo.Facets.OfType<IFlowCardFct>().SingleOrDefault();

                if (readFacet == null)
                {
                    var createFlowCardFct = platform.Create<IFlowCardFct>();

                    createFlowCardFct.TeamNId = command.TeamNId;
                    createFlowCardFct.PlanWorkOrderId = command.PlanWorkOrderId;
                    createFlowCardFct.ProductionOrderId = command.ProductionOrderId;
                    createFlowCardFct.Creator = CurrentUser.Name;

                    wo.Facets.Add(createFlowCardFct);
                }
                else
                {
                    readFacet.TeamNId = command.TeamNId;
                    readFacet.PlanWorkOrderId = command.PlanWorkOrderId;
                    readFacet.ProductionOrderId = command.ProductionOrderId;
                    readFacet.Creator = CurrentUser.Name;
                }

                platform.Submit(wo);


                //响应
                return new CreateWorkOrderAsFlowCardFromProcess.Response() { Id = wo.Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateWorkOrderAsFlowCardFromProcess.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
