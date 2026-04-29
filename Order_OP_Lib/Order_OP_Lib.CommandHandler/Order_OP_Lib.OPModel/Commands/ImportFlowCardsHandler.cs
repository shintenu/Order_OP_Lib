using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.SDK.Diagnostics.Tracing;
using Siemens.SimaticIT.U4DM.MasterData.FB_MS_BOP.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Commands;
using System.Threading.Tasks;
using Siemens.SimaticIT.UADM.MasterData.FB_MS_MAT.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.U4DM.RD.FB.ReferenceData.ConfigKey.RFModel.DataModel.ProjectionModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.MasterData.MAT_MS.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.OperationalData.MAT_OP.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Types;
using Siemens.SimaticIT.SDK.Diagnostics.Common;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class ImportFlowCardsHandlerShell
    {
        /// <summary>
        /// 流转卡导入接口
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private ImportFlowCards.Response ImportFlowCardsHandler(ImportFlowCards command)
        {
            ITracer tracer = platform.Tracer;
            var CurrentUser = platform.Principal.Identity;
            
            try
            {
                if (command.FlowCardImportList == null || command.FlowCardImportList.Count == 0)
                    throw new Exception("导入流转卡列表为空！");

                List<Guid> successIds = new List<Guid>();
                List<string> errorMessages = new List<string>();
                int successCount = 0;
                int failCount = 0;

                foreach (var flowCardParam in command.FlowCardImportList)
                {
                    try
                    {
                        var result = ImportSingleFlowCard(flowCardParam, CurrentUser.Name, tracer);
                        if (result.Succeeded)
                        {
                            successIds.Add(result.Id);
                            successCount++;
                        }
                        else
                        {
                            errorMessages.Add($"流转卡【{flowCardParam.FlowCardNId}】导入失败：{result.ErrorMessage}");
                            failCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add($"流转卡【{flowCardParam.FlowCardNId}】导入异常：{ex.Message}");
                        failCount++;
                    }
                }

                tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Informational, 
                    $"流转卡导入完成，成功：{successCount}，失败：{failCount}");

                if (failCount > 0 && successCount == 0)
                {
                    return new ImportFlowCards.Response 
                    { 
                        Error = new ExecutionError(-999, $"全部导入失败：{string.Join("; ", errorMessages)}") 
                    };
                }

                return new ImportFlowCards.Response 
                { 
                    Ids = successIds,
                    SuccessCount = successCount,
                    FailCount = failCount,
                    ErrorMessages = errorMessages
                };
            }
            catch (Exception ex)
            {
                tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Error, 
                    $"流转卡导入异常：{ex.Message}");
                return new ImportFlowCards.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }

        /// <summary>
        /// 导入单个流转卡
        /// </summary>
        private ImportSingleResult ImportSingleFlowCard(FlowCardImportParameterType param, string currentUser, ITracer tracer)
        {
            try
            {
                var existingWorkOrder = platform.Query<IWorkOrder>()
                    .Include("Facets")
                    .Where(o => o.NId == param.FlowCardNId)
                    .FirstOrDefault();

                if (existingWorkOrder != null)
                {
                    return UpdateExistingFlowCard(existingWorkOrder, param, currentUser, tracer);
                }
                else
                {
                    return CreateNewFlowCard(param, currentUser, tracer);
                }
            }
            catch (Exception ex)
            {
                return new ImportSingleResult { Succeeded = false, ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// 更新已存在的流转卡
        /// </summary>
        private ImportSingleResult UpdateExistingFlowCard(IWorkOrder workOrder, FlowCardImportParameterType param, string currentUser, ITracer tracer)
        {
            try
            {
                var flowCardFct = workOrder.Facets.OfType<IFlowCardFct>().SingleOrDefault();
                
                if (flowCardFct != null)
                {
                    if (!string.IsNullOrEmpty(param.TeamNId))
                        flowCardFct.TeamNId = param.TeamNId;
                    if (!string.IsNullOrEmpty(param.Users))
                        flowCardFct.Users = param.Users;
                    if (param.WorkHours.HasValue)
                        flowCardFct.WorkHours = param.WorkHours.Value;
                    if (!string.IsNullOrEmpty(param.TeamNId_QI))
                        flowCardFct.TeamNId_QI = param.TeamNId_QI;
                    if (!string.IsNullOrEmpty(param.Users_QI))
                        flowCardFct.Users_QI = param.Users_QI;
                    if (!string.IsNullOrEmpty(param.FlowCardType))
                        flowCardFct.FlowCardType = param.FlowCardType;
                    if (!string.IsNullOrEmpty(param.Note))
                        flowCardFct.Note = param.Note;
                    
                    flowCardFct.LastUpdatePerson = currentUser;
                    flowCardFct.UpdateDate = DateTime.Now;
                }

                if (param.EstimatedStartTime.HasValue)
                    workOrder.EstimatedStartTime = param.EstimatedStartTime.Value;
                if (param.EstimatedEndTime.HasValue)
                    workOrder.EstimatedEndTime = param.EstimatedEndTime.Value;
                if (param.DueDate.HasValue)
                    workOrder.DueDate = param.DueDate.Value;
                if (param.Quantity.HasValue)
                    workOrder.InitialQuantity = param.Quantity.Value;

                platform.Submit(workOrder);

                tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Informational, 
                    $"流转卡【{param.FlowCardNId}】更新成功");

                return new ImportSingleResult { Succeeded = true, Id = workOrder.Id };
            }
            catch (Exception ex)
            {
                return new ImportSingleResult { Succeeded = false, ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// 创建新的流转卡
        /// </summary>
        private ImportSingleResult CreateNewFlowCard(FlowCardImportParameterType param, string currentUser, ITracer tracer)
        {
            try
            {
                if (string.IsNullOrEmpty(param.ProductionOrderId) && string.IsNullOrEmpty(param.ProductionOrderNo))
                    return new ImportSingleResult { Succeeded = false, ErrorMessage = "生产订单ID和订单号不能同时为空" };

                Guid productionOrderId = Guid.Empty;
                if (!string.IsNullOrEmpty(param.ProductionOrderId))
                {
                    productionOrderId = Guid.Parse(param.ProductionOrderId);
                }
                else
                {
                    var productionOrder = platform.Query<IProductionOrder>()
                        .Where(o => o.No == param.ProductionOrderNo)
                        .FirstOrDefault();
                    if (productionOrder == null)
                        return new ImportSingleResult { Succeeded = false, ErrorMessage = $"生产订单【{param.ProductionOrderNo}】不存在" };
                    productionOrderId = productionOrder.Id;
                }

                var productionOrderEntity = platform.GetEntity<IProductionOrder>(productionOrderId);
                if (productionOrderEntity == null)
                    return new ImportSingleResult { Succeeded = false, ErrorMessage = "生产订单不存在" };

                IAsPlannedBOP asPlannedBOP = null;
                if (param.AsPlannedBOPId.HasValue && param.AsPlannedBOPId != Guid.Empty)
                {
                    asPlannedBOP = platform.ProjectionQuery<IAsPlannedBOP>()
                        .Include("Processes")
                        .Where(o => o.Id == param.AsPlannedBOPId.Value)
                        .FirstOrDefault();
                }
                else if (!string.IsNullOrEmpty(param.BaselineUId))
                {
                    asPlannedBOP = platform.ProjectionQuery<IAsPlannedBOP>()
                        .Include("Processes")
                        .Where(o => o.BaselineUId == param.BaselineUId)
                        .FirstOrDefault();
                }

                if (asPlannedBOP == null)
                    return new ImportSingleResult { Succeeded = false, ErrorMessage = "未找到对应的工艺BOP" };

                var process = asPlannedBOP.Processes.FirstOrDefault();
                if (process == null)
                    return new ImportSingleResult { Succeeded = false, ErrorMessage = "BOP中未找到工序" };

                var dm_material = platform.ProjectionQuery<IDM_Material>()
                    .Include("Material")
                    .Where(o => o.Id == process.FinalMaterialId)
                    .FirstOrDefault();
                
                if (dm_material == null)
                    return new ImportSingleResult { Succeeded = false, ErrorMessage = "未找到物料定义" };

                string wo_NId = param.FlowCardNId;
                if (string.IsNullOrEmpty(wo_NId))
                {
                    wo_NId = NumberHelper.GenerateNumber(platform, platform.Create<IWorkOrder>());
                }

                decimal quantity = param.Quantity ?? productionOrderEntity.Qty;
                string productionTypeNId = param.ProductionTypeNId ?? "Batch";

                var cmd = new CreateWorkOrderFromProcess
                {
                    AsPlannedId = asPlannedBOP.Id,
                    BatchId = param.BatchId ?? NumberHelper.GenerateBatchId(platform, dm_material.Id, dm_material.Material.NId),
                    ERPOrder = param.ERPOrder ?? productionOrderEntity.No,
                    DueDate = param.DueDate ?? productionOrderEntity.PlanEndDate,
                    EstimatedStartTime = param.EstimatedStartTime ?? productionOrderEntity.PlanStartDate,
                    EstimatedEndTime = param.EstimatedEndTime ?? productionOrderEntity.PlanEndDate,
                    FinalMaterialId = dm_material.Id,
                    NId = wo_NId,
                    ProcessId = process.Id,
                    Plant = process.Plant ?? productionOrderEntity.Plant,
                    ProductionTypeNId = productionTypeNId,
                    Quantity = quantity
                };

                var resp = platform.CallCommand<CreateWorkOrderFromProcess, CreateWorkOrderFromProcess.Response>(cmd);
                if (!resp.Succeeded)
                    return new ImportSingleResult { Succeeded = false, ErrorMessage = $"创建工作订单失败：{resp.Error.ErrorMessage}" };

                var workOrder = platform.Query<IWorkOrder>()
                    .Include("Facets")
                    .Where(o => o.Id == resp.Id)
                    .FirstOrDefault();

                if (workOrder == null)
                    return new ImportSingleResult { Succeeded = false, ErrorMessage = "创建工作订单后查询失败" };

                decimal workHours = param.WorkHours ?? 0;
                if (!string.IsNullOrEmpty(dm_material.Material.NId))
                {
                    var key_name = "WorkHours_" + dm_material.Material.NId;
                    var config = platform.ProjectionQuery<IConfigurationKey>()
                        .Where(o => o.NId == key_name)
                        .FirstOrDefault();
                    if (config != null && !param.WorkHours.HasValue)
                    {
                        workHours = Convert.ToDecimal(config.Val);
                    }
                }

                string PDM_No = string.Empty;
                var material = platform.ProjectionQuery<IMaterial>()
                    .Include("Properties")
                    .Where(o => o.Id == dm_material.Material_Id.Value)
                    .FirstOrDefault();
                if (material != null)
                {
                    var material_property = material.Properties.Where(o => o.NId == "PDM编码").FirstOrDefault();
                    if (material_property != null)
                        PDM_No = material_property.PropertyValue;
                }

                var flowCardFct = platform.Create<IFlowCardFct>();
                flowCardFct.TeamNId = param.TeamNId;
                flowCardFct.PlanWorkOrderId = param.PlanWorkOrderId;
                flowCardFct.ProductionOrderId = productionOrderId;
                flowCardFct.Creator = currentUser;
                flowCardFct.Users = param.Users;
                flowCardFct.WorkHours = workHours;
                flowCardFct.TeamNId_QI = param.TeamNId_QI;
                flowCardFct.Users_QI = param.Users_QI;
                flowCardFct.PDM_No = PDM_No;
                flowCardFct.Type = productionOrderEntity.ProductionManager;
                flowCardFct.FlowCardType = param.FlowCardType;
                flowCardFct.ReWoOpNId = param.ReWoOpNId;
                flowCardFct.Note = param.Note;
                flowCardFct.LastUpdatePerson = currentUser;
                flowCardFct.UpdateDate = DateTime.Now;

                workOrder.Facets.Add(flowCardFct);

                if (param.ParentOrderId.HasValue && param.ParentOrderId != Guid.Empty)
                    workOrder.ParentOrder_Id = param.ParentOrderId;

                platform.Submit(workOrder);

                if (param.SerialNumberCodes != null && param.SerialNumberCodes.Count > 0)
                {
                    var assignCmd = new CreateAndAssignProducedMaterialItems
                    {
                        WorkOrderId = workOrder.Id,
                        WorkOrderNId = workOrder.NId,
                        MaterialDefinitionId = dm_material.Id,
                        SerialNumberCodes = param.SerialNumberCodes
                    };
                    var assignResp = platform.CallCommand<CreateAndAssignProducedMaterialItems, CreateAndAssignProducedMaterialItems.Response>(assignCmd);
                    if (!assignResp.Succeeded)
                    {
                        tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Warning, 
                            $"流转卡【{wo_NId}】绑定序列号失败：{assignResp.Error.ErrorMessage}");
                    }
                }

                tracer.Write("Siemens-SimaticIT-Trace-BusinessLogic", Category.Informational, 
                    $"流转卡【{wo_NId}】创建成功");

                return new ImportSingleResult { Succeeded = true, Id = workOrder.Id };
            }
            catch (Exception ex)
            {
                return new ImportSingleResult { Succeeded = false, ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// 单个导入结果
        /// </summary>
        private class ImportSingleResult
        {
            public bool Succeeded { get; set; }
            public Guid Id { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}
