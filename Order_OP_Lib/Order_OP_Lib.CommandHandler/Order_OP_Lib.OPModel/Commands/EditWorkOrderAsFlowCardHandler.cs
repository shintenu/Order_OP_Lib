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

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class EditWorkOrderAsFlowCardHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private EditWorkOrderAsFlowCard.Response EditWorkOrderAsFlowCardHandler(EditWorkOrderAsFlowCard command)
        {
            ITracer tracer = platform.Tracer;
            try
            {
                var CurrentUser = platform.Principal.Identity;

                var wo = platform.Query<IWorkOrder>().Include("Facets").Include("ProductionType").Where(x => x.Id == command.Id).FirstOrDefault();

                var editWorkOrderInstance = new EditWorkOrder
                {
                    //ActualStartTime = command.ActualStartTime,
                    //DueDate = command.DueDate,
                    //FinalMaterialId = command.FinalMaterialId,
                    Notes = string.IsNullOrEmpty(command.Notes) ? wo.Notes : command.Notes,
                    Plant = string.IsNullOrEmpty(command.Plant) ? wo.Plant : command.Plant,
                    NId = string.IsNullOrEmpty(command.NId) ? wo.ParentBatch : command.NId,
                    Name = string.IsNullOrEmpty(command.Name) ? wo.ParentBatch : command.Name,
                    ParentBatch = string.IsNullOrEmpty(command.ParentBatch) ? wo.ParentBatch : command.ParentBatch,
                    ProductionTypeNId = string.IsNullOrEmpty(command.ProductionTypeNId) ? wo.ProductionType.NId : command.ProductionTypeNId,
                    ERPOrder = string.IsNullOrEmpty(command.ERPOrder) ? wo.ERPOrder : command.ERPOrder,
                    BatchId = command.BatchId,
                    Priority = command.Priority.HasValue ? command.Priority : wo.Priority,
                    PlannedTargetQuantity = command.PlannedTargetQuantity.HasValue ? command.PlannedTargetQuantity : wo.PlannedTargetQuantity,
                    Id = command.Id,
                    EstimatedEndTime = command.EstimatedEndTime.HasValue ? command.EstimatedEndTime : wo.EstimatedEndTime,
                    EstimatedStartTime = command.EstimatedStartTime.HasValue ? command.EstimatedStartTime : wo.EstimatedStartTime,
                    InitialQuantity = command.InitialQuantity.HasValue ? command.InitialQuantity : wo.InitialQuantity,
                };

                var resp = platform.CallCommand<EditWorkOrder, EditWorkOrder.Response>(editWorkOrderInstance);
                if (!resp.Succeeded)
                    throw new Exception("调用平台更新工作订单失败！" + resp.Error.ErrorMessage);

                if (command.FlowCardFct != null)
                {
                    var readFacet = wo.Facets.OfType<IFlowCardFct>().SingleOrDefault();

                    if (readFacet == null)
                    {
                        var createFlowCardFct = platform.Create<IFlowCardFct>();
                        if (!string.IsNullOrEmpty(command.FlowCardFct.Creator))
                            createFlowCardFct.Creator = command.FlowCardFct.Creator;
                        if (!GuidIsNullOrEmpty(command.FlowCardFct.ProductionOrderId))
                            createFlowCardFct.ProductionOrderId = command.FlowCardFct.ProductionOrderId;
                        if (!GuidIsNullOrEmpty(command.FlowCardFct.PlanWorkOrderId))
                            createFlowCardFct.PlanWorkOrderId = command.FlowCardFct.PlanWorkOrderId;
                        if (!string.IsNullOrEmpty(command.FlowCardFct.Type))
                            createFlowCardFct.Type = command.FlowCardFct.Type;
                        if (!string.IsNullOrEmpty(command.FlowCardFct.TeamNId))
                            createFlowCardFct.TeamNId = command.FlowCardFct.TeamNId;
                        if (!string.IsNullOrEmpty(command.FlowCardFct.TeamNId_QI))
                            createFlowCardFct.TeamNId_QI = command.FlowCardFct.TeamNId_QI;
                        if (command.FlowCardFct.WorkHours != null)
                            createFlowCardFct.WorkHours = command.FlowCardFct.WorkHours;
                        if (command.FlowCardFct.WorkHours_Report != null)
                            createFlowCardFct.WorkHours_Report = command.FlowCardFct.WorkHours_Report;
                        if (command.FlowCardFct.ReWoOpNId != null)
                            createFlowCardFct.ReWoOpNId = command.FlowCardFct.ReWoOpNId;
                        if (!string.IsNullOrEmpty(command.FlowCardFct.FileIds))
                            createFlowCardFct.FileIds = command.FlowCardFct.FileIds;


                        createFlowCardFct.Users = command.FlowCardFct.Users;
                        createFlowCardFct.Users_QI = command.FlowCardFct.Users_QI;

                        wo.Facets.Add(createFlowCardFct);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(command.FlowCardFct.Creator))
                            readFacet.Creator = command.FlowCardFct.Creator;
                        if (!GuidIsNullOrEmpty(command.FlowCardFct.ProductionOrderId))
                            readFacet.ProductionOrderId = command.FlowCardFct.ProductionOrderId;
                        if (!GuidIsNullOrEmpty(command.FlowCardFct.PlanWorkOrderId))
                            readFacet.PlanWorkOrderId = command.FlowCardFct.PlanWorkOrderId;
                        if (!string.IsNullOrEmpty(command.FlowCardFct.Type))
                            readFacet.Type = command.FlowCardFct.Type;
                        if (!string.IsNullOrEmpty(command.FlowCardFct.TeamNId))
                            readFacet.TeamNId = command.FlowCardFct.TeamNId;
                        if (!string.IsNullOrEmpty(command.FlowCardFct.TeamNId_QI))
                            readFacet.TeamNId_QI = command.FlowCardFct.TeamNId_QI;
                        if (command.FlowCardFct.WorkHours != null)
                            readFacet.WorkHours = command.FlowCardFct.WorkHours;
                        if (command.FlowCardFct.WorkHours_Report != null)
                            readFacet.WorkHours_Report = command.FlowCardFct.WorkHours_Report;
                        if (!string.IsNullOrEmpty(command.FlowCardFct.FileIds))
                            readFacet.FileIds = command.FlowCardFct.FileIds;

                        readFacet.Users = command.FlowCardFct.Users;
                        readFacet.Users_QI = command.FlowCardFct.Users_QI;
                    }
                }

                platform.Submit(wo);

                //响应
                return new EditWorkOrderAsFlowCard.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new EditWorkOrderAsFlowCard.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
        public bool GuidIsNullOrEmpty(Guid? guid)
        {
            if (guid == null) return true;

            if (guid == Guid.Empty) return true;

            return false;
        }
    }
}
