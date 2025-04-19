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
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.RD.FB.ReferenceData.ConfigKey.RFModel.DataModel.ProjectionModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Types;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateFlowCardsForReWorkHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateFlowCardsForReWork.Response CreateFlowCardsForReWorkHandler(CreateFlowCardsForReWork command)
        {
            ITracer tracer = platform.Tracer;
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var parentOrder_facet = platform.Query<IFlowCardFct>().Where(o => o.WorkOrder_Id == command.ParentOrder).FirstOrDefault();

                var resp = platform.CallCommand<CreateFlowCards, CreateFlowCards.Response>(new CreateFlowCards
                {
                    BaselineUId = command.BaselineUId,
                    DueDate = command.DueDate,
                    ERPOrder = command.ERPOrder,
                    EstimatedEndTime = command.EstimatedEndTime,
                    EstimatedStartTime = command.EstimatedStartTime,
                    FlowCardType = command.FlowCardType,
                    ParentOrder = command.ParentOrder,
                    Plant = command.Plant,
                    PlanWorkOrderId = command.PlanWorkOrderId,
                    ProductionOrderId = parentOrder_facet.ProductionOrderId.Value,
                    ProductionTypeNId = command.ProductionTypeNId,
                    Qty = command.Qty,
                    ReWoOpNId = command.ReWoOpNId,
                    SerialNumberCodes = command.SerialNumberCodes,
                    TeamNId = command.TeamNId_QI,
                    TeamNId_QI = command.TeamNId_QI,
                    Users = command.Users,
                    Users_QI = command.Users_QI,
                    WorkOrdersData = command.WorkOrdersData,
                });

                if (!resp.Succeeded) throw new Exception("生成流转卡失败：" + resp.Error.ErrorMessage);

                //    var parentOrder = platform.GetEntity<IWorkOrder>(command.ParentOrder);

                //    var asPlannedBOP = platform.ProjectionQuery<IAsPlannedBOP>().Include("Processes").Where(o => o.BaselineUId == command.BaselineUId).FirstOrDefault();

                //    List<Task<CreateWorkOrderFromProcess.Response>> taskList = new List<Task<CreateWorkOrderFromProcess.Response>>();

                //    var process = asPlannedBOP.Processes.First();

                //    var dm_material = platform.ProjectionQuery<IDM_Material>().Include("Material").Where(o => o.Id == process.FinalMaterialId).FirstOrDefault();
                //    var materialNId = dm_material.Material.NId;


                //    //若为序列生产则拆分为单件
                //    if (dm_material.SerialNumberProfile.Value)
                //    {
                //        if (command.Qty > command.SerialNumberCodes.Count)
                //            throw new Exception("提交序列号数量【" + command.SerialNumberCodes.Count + "】小于订单数量【" + command.Qty + "】！");

                //        //序列生产
                //        for (int i = 0; i < command.Qty; i++)
                //        {
                //            var cmd = new CreateWorkOrderFromProcess
                //            {
                //                AsPlannedId = asPlannedBOP.Id,
                //                //BatchId = NumberHelper.GenerateBatchId(platform, dm_material.Id, materialNId),
                //                //ERPOrder = command.ERPOrder,
                //                DueDate = command.DueDate,
                //                EstimatedStartTime = command.EstimatedStartTime,
                //                EstimatedEndTime = command.EstimatedEndTime,
                //                FinalMaterialId = dm_material.Id,
                //                NId = "R_" + NumberHelper.GenerateNumber(platform, platform.Create<IWorkOrder>()),
                //                Plant = command.Plant,
                //                ProcessId = process.Id,
                //                ProductionTypeNId = command.ProductionTypeNId,
                //                Quantity = 1
                //            };

                //            taskList.Add(platform.SendCommand<CreateWorkOrderFromProcess, CreateWorkOrderFromProcess.Response>(cmd));
                //        }
                //    }
                //    else
                //    {
                //        //批次生产
                //        var cmd = new CreateWorkOrderFromProcess
                //        {
                //            AsPlannedId = asPlannedBOP.Id,
                //            BatchId = NumberHelper.GenerateBatchId(platform, dm_material.Id, materialNId),
                //            //ERPOrder = command.ERPOrder,
                //            DueDate = command.DueDate,
                //            EstimatedStartTime = command.EstimatedStartTime,
                //            EstimatedEndTime = command.EstimatedEndTime,
                //            FinalMaterialId = dm_material.Id,
                //            NId = "R_" + NumberHelper.GenerateNumber(platform, platform.Create<IWorkOrder>()),
                //            Plant = command.Plant,
                //            ProcessId = process.Id,
                //            ProductionTypeNId = command.ProductionTypeNId,
                //            Quantity = dm_material.SerialNumberProfile.Value ? 1 : command.Qty
                //        };

                //        taskList.Add(platform.SendCommand<CreateWorkOrderFromProcess, CreateWorkOrderFromProcess.Response>(cmd));

                //    }



                //    Task.WaitAll(taskList.ToArray());

                //    List<Guid> ids = new List<Guid>();

                //    foreach (var task in taskList)
                //    {

                //        if (!task.Result.Succeeded)
                //            throw new Exception("调用平台添加工作订单(按计划)失败！" + task.Result.Error.ErrorMessage);

                //        ids.Add(task.Result.Id);
                //    }

                //    var wos = platform.Query<IWorkOrder>().Include("Facets").Where(x => ids.Contains(x.Id)).ToList();

                //    //绑定序列号
                //    List<Task<AssignProducedMaterialItems.Response>> _taskList = new List<Task<AssignProducedMaterialItems.Response>>();
                //    if (command.SerialNumberCodes?.Count > 0)
                //    {

                //        for (int i = 0; i < wos.Count; i++)
                //        {
                //            var cmd = new AssignProducedMaterialItems
                //            {
                //                WorkOrderId = wos[i].Id,
                //                WorkOrderNId = wos[i].NId,
                //                SerialNumbers = new List<MaterialItemParameterType>()
                //                {
                //                    new MaterialItemParameterType()
                //                    {
                //                        MaterialDefinitionNId = materialNId,
                //                        SerialNumber = command.SerialNumberCodes[i],
                //                        NId = command.SerialNumberCodes[i]
                //                    }
                //                }
                //            };

                //            _taskList.Add(platform.SendCommand<AssignProducedMaterialItems, AssignProducedMaterialItems.Response>(cmd));

                //        }
                //    }

                //    decimal workHours = 0;

                //    var key_name = "WorkHours_" + materialNId;
                //    var config = platform.ProjectionQuery<IConfigurationKey>().Where(o => o.NId == key_name).FirstOrDefault();

                //    if (dm_material.SerialNumberProfile.Value)
                //    {
                //        if (config == null)
                //            throw new Exception("产品 <" + dm_material.Material.NId + "> 尚未配置标准工时（" + key_name + "）！");
                //        else
                //            workHours = Convert.ToDecimal(config.Val);
                //    }

                //    var parentOrder_facet = platform.Query<IFlowCardFct>().Where(o => o.WorkOrder_Id == command.ParentOrder).FirstOrDefault();

                //    foreach (var wo in wos)
                //    {
                //        var readFacet = wo.Facets.OfType<IFlowCardFct>().SingleOrDefault();

                //        if (readFacet == null)
                //        {
                //            var createFlowCardFct = platform.Create<IFlowCardFct>();

                //            createFlowCardFct.TeamNId = command.TeamNId;
                //            //createFlowCardFct.PlanWorkOrderId = command.PlanWorkOrderId;
                //            createFlowCardFct.ProductionOrderId = parentOrder_facet.ProductionOrderId;
                //            createFlowCardFct.Creator = CurrentUser.Name;
                //            createFlowCardFct.Users = command.Users;
                //            createFlowCardFct.WorkHours = 0;
                //            createFlowCardFct.TeamNId_QI = command.TeamNId_QI;
                //            createFlowCardFct.Users_QI = command.Users_QI;
                //            createFlowCardFct.ReWoOpNId = command.ReWoOpNId;//返修工序NId
                //            createFlowCardFct.Type = parentOrder_facet.Type;//判断产品类型字段（生产管理者）
                //            createFlowCardFct.FlowCardType = command.FlowCardType;

                //            wo.Facets.Add(createFlowCardFct);
                //        }
                //        else
                //        {
                //            readFacet.TeamNId = command.TeamNId;
                //            //readFacet.PlanWorkOrderId = command.PlanWorkOrderId;
                //            readFacet.ProductionOrderId = parentOrder_facet.ProductionOrderId;
                //            readFacet.Creator = CurrentUser.Name;
                //            readFacet.Users = command.Users;
                //            readFacet.WorkHours = 0;
                //            readFacet.TeamNId_QI = command.TeamNId_QI;
                //            readFacet.Users_QI = command.Users_QI;
                //            readFacet.ReWoOpNId = command.ReWoOpNId;//返修工序NId
                //            readFacet.Type = parentOrder_facet.Type;//判断产品类型字段（生产管理者）
                //            readFacet.FlowCardType = command.FlowCardType;
                //        }
                //    }

                //    //绑定父订单
                //    wos.ForEach(o => o.ParentOrder_Id = command.ParentOrder);

                //    //if (wos.Count > 10)
                //    //{
                //    //    platform.BulkImport(wos, new BulkImportOptions());
                //    //}
                //    //else
                //    {
                //        wos.ForEach(wo => platform.Submit(wo));
                //    }

                //    //更新父订单返修数量
                //    var reworkedQty = wos.Sum(o => o.InitialQuantity).Value;
                //    parentOrder.ReworkedQuantity += reworkedQty;
                //    platform.Submit(parentOrder);

                //    if (_taskList.Count > 0)
                //    {
                //        Task.WaitAll(_taskList.ToArray());

                //        foreach (var _task in _taskList)
                //        {
                //            if (!_task.Result.Succeeded)
                //                throw new Exception("调用平台绑定序列号失败！" + _task.Result.Error.ErrorMessage);
                //        }

                //        var serialNumberInfos = platform.Query<ISerialNumberInfo>().Where(o => command.SerialNumberCodes.Contains(o.No)).ToList();

                //        serialNumberInfos.ForEach(o => o.IsUsed = true);

                //        platform.BulkImport(serialNumberInfos, new BulkImportOptions());
                //    }


                //响应
                return new CreateFlowCardsForReWork.Response() { Ids = resp.Ids };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateFlowCardsForReWork.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
