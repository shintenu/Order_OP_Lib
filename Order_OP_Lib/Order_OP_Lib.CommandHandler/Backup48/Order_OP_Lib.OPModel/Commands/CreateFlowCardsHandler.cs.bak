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

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateFlowCardsHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateFlowCards.Response CreateFlowCardsHandler(CreateFlowCards command)
        {

            ITracer tracer = platform.Tracer;
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var productionOrder = platform.GetEntity<IProductionOrder>(command.ProductionOrderId);

                var asPlannedBOP = platform.ProjectionQuery<IAsPlannedBOP>().Include("Processes").Where(o => o.BaselineUId == command.BaselineUId).FirstOrDefault();

                List<Task<CreateWorkOrderFromProcess.Response>> taskList = new List<Task<CreateWorkOrderFromProcess.Response>>();

                var process = asPlannedBOP.Processes.First();

                var dm_material = platform.ProjectionQuery<IDM_Material>().Include("Material").Where(o => o.Id == process.FinalMaterialId).FirstOrDefault();
                var materialNId = dm_material.Material.NId;

                //流转卡号
                string wo_NId = NumberHelper.GenerateNumber(platform, platform.Create<IWorkOrder>());

                if (!string.IsNullOrEmpty(command.ReWoOpNId)) wo_NId = "R_" + wo_NId;



                //若为序列生产则拆分为单件
                //if (dm_material.SerialNumberProfile.Value)
                if (command.ProductionTypeNId == "Serialized")
                {
                    if (command.SerialNumberCodes == null)
                        throw new Exception("提交序列号为空！");
                    if (command.Qty > command.SerialNumberCodes.Count)
                        throw new Exception("提交序列号数量【" + command.SerialNumberCodes.Count + "】小于订单数量【" + command.Qty + "】！");




                    //序列生产
                    for (int i = 0; i < command.Qty; i++)
                    {
                        var cmd = new CreateWorkOrderFromProcess
                        {
                            AsPlannedId = asPlannedBOP.Id,
                            //BatchId = NumberHelper.GenerateBatchId(platform, dm_material.Id, materialNId),
                            ERPOrder = command.ERPOrder,
                            DueDate = command.DueDate,
                            EstimatedStartTime = command.EstimatedStartTime,
                            EstimatedEndTime = command.EstimatedEndTime,
                            FinalMaterialId = dm_material.Id,
                            NId = wo_NId,
                            ProcessId = process.Id,
                            Plant = process.Plant,
                            ProductionTypeNId = command.ProductionTypeNId,
                            Quantity = 1
                        };
                        //var resp = platform.CallCommand<CreateWorkOrderFromProcess, CreateWorkOrderFromProcess.Response>(cmd);

                        taskList.Add(platform.SendCommand<CreateWorkOrderFromProcess, CreateWorkOrderFromProcess.Response>(cmd));
                    }
                }
                else
                {
                    string BatchId = string.Empty;

                    if (command.SerialNumberCodes != null && command.SerialNumberCodes.Count > 0)
                        BatchId = command.SerialNumberCodes.FirstOrDefault();
                    else
                        BatchId = NumberHelper.GenerateBatchId(platform, dm_material.Id, materialNId);

                    //批次生产
                    var cmd = new CreateWorkOrderFromProcess
                    {
                        AsPlannedId = asPlannedBOP.Id,
                        BatchId = BatchId,
                        ERPOrder = command.ERPOrder,
                        DueDate = command.DueDate,
                        EstimatedStartTime = command.EstimatedStartTime,
                        EstimatedEndTime = command.EstimatedEndTime,
                        FinalMaterialId = dm_material.Id,
                        NId = wo_NId,
                        ProcessId = process.Id,
                        Plant = process.Plant,
                        ProductionTypeNId = command.ProductionTypeNId,
                        Quantity = command.Qty
                    };




                    taskList.Add(platform.SendCommand<CreateWorkOrderFromProcess, CreateWorkOrderFromProcess.Response>(cmd));

                }

                Task.WaitAll(taskList.ToArray());

                List<Guid> ids = new List<Guid>();

                foreach (var task in taskList)
                {

                    if (!task.Result.Succeeded)
                        throw new Exception("调用平台添加工作订单(按计划)失败！" + task.Result.Error.ErrorMessage);

                    ids.Add(task.Result.Id);
                }

                var wos = platform.Query<IWorkOrder>().Include("Facets").Where(x => ids.Contains(x.Id)).ToList();




                List<Task<CreateAndAssignProducedMaterialItems.Response>> _taskList_CreateAndAssign = new List<Task<CreateAndAssignProducedMaterialItems.Response>>();

                List<Task<AssignProducedMaterialItems.Response>> _taskList_Assign = new List<Task<AssignProducedMaterialItems.Response>>();


                if (command.ProductionTypeNId == "Serialized" && command.SerialNumberCodes?.Count > 0)
                {
                    for (int i = 0; i < wos.Count; i++)
                    {
                        //查询序列号是否存在
                        string code = command.SerialNumberCodes[i];
                        var materialTrackingUnit = platform.Query<IMaterialTrackingUnit>().Where(o => o.Code == code).FirstOrDefault();

                        if (materialTrackingUnit == null)
                        {
                            //创建并绑定序列号
                            var cmd = new CreateAndAssignProducedMaterialItems
                            {
                                WorkOrderId = wos[i].Id,
                                WorkOrderNId = wos[i].NId,
                                MaterialDefinitionId = dm_material.Id,
                                SerialNumberCodes = new List<string>() { command.SerialNumberCodes[i] }
                            };
                            _taskList_CreateAndAssign.Add(platform.SendCommand<CreateAndAssignProducedMaterialItems, CreateAndAssignProducedMaterialItems.Response>(cmd));
                        }
                        else
                        {
                            //绑定序列号
                            var cmd = new AssignProducedMaterialItems
                            {
                                WorkOrderId = wos[i].Id,
                                WorkOrderNId = wos[i].NId,
                                SerialNumbers = new List<MaterialItemParameterType>() { new MaterialItemParameterType {
                                    SerialNumber = materialTrackingUnit.Code,
                                    NId = materialTrackingUnit.NId,
                                    MaterialDefinitionNId = materialTrackingUnit.MaterialNId
                                } },
                            };
                            _taskList_Assign.Add(platform.SendCommand<AssignProducedMaterialItems, AssignProducedMaterialItems.Response>(cmd));
                        }

                    }
                }
                //绑定序列号



                decimal workHours = 0;

                var key_name = "WorkHours_" + materialNId;
                var config = platform.ProjectionQuery<IConfigurationKey>().Where(o => o.NId == key_name).FirstOrDefault();

                if (!command.FlowCardType.Contains("_M0_"))
                {
                    if (productionOrder.ProductionManager == "ZJ1")
                    {
                        if (config == null)
                            throw new Exception("该钻机产品 <" + dm_material.Material.NId + "> 尚未配置标准工时（" + key_name + "）！");
                        else
                            workHours = Convert.ToDecimal(config.Val);
                    }
                }

                var material = platform.ProjectionQuery<IMaterial>().Include("Properties").Where(o => o.Id == dm_material.Material_Id.Value).FirstOrDefault();

                var material_property = material.Properties.Where(o => o.NId == "PDM编码").FirstOrDefault();

                string PDM_No = string.Empty;

                if (material_property != null) PDM_No = material_property.PropertyValue;


                foreach (var wo in wos)
                {
                    var readFacet = wo.Facets.OfType<IFlowCardFct>().SingleOrDefault();

                    if (readFacet == null)
                    {
                        var createFlowCardFct = platform.Create<IFlowCardFct>();

                        createFlowCardFct.TeamNId = command.TeamNId;
                        createFlowCardFct.PlanWorkOrderId = command.PlanWorkOrderId;
                        createFlowCardFct.ProductionOrderId = command.ProductionOrderId;
                        createFlowCardFct.Creator = CurrentUser.Name;
                        createFlowCardFct.Users = command.Users;
                        createFlowCardFct.WorkHours = workHours;
                        createFlowCardFct.TeamNId_QI = command.TeamNId_QI;
                        createFlowCardFct.Users_QI = command.Users_QI;
                        createFlowCardFct.PDM_No = PDM_No;
                        createFlowCardFct.Type = productionOrder.ProductionManager;//判断产品类型字段（生产管理者）
                        createFlowCardFct.FlowCardType = command.FlowCardType;
                        createFlowCardFct.ReWoOpNId = command.ReWoOpNId;//返修工序NId

                        wo.Facets.Add(createFlowCardFct);
                    }
                    else
                    {
                        readFacet.TeamNId = command.TeamNId;
                        readFacet.PlanWorkOrderId = command.PlanWorkOrderId;
                        readFacet.ProductionOrderId = command.ProductionOrderId;
                        readFacet.Creator = CurrentUser.Name;
                        readFacet.Users = command.Users;
                        readFacet.WorkHours = workHours;
                        readFacet.TeamNId_QI = command.TeamNId_QI;
                        readFacet.Users_QI = command.Users_QI;
                        readFacet.PDM_No = PDM_No;
                        readFacet.Type = productionOrder.ProductionManager;//判断产品类型字段（生产管理者）
                        readFacet.FlowCardType = command.FlowCardType;
                        readFacet.ReWoOpNId = command.ReWoOpNId;//返修工序NId
                    }
                }
                //if (wos.Count > 10)
                //{
                //    platform.BulkImport(wos, new BulkImportOptions());
                //}
                //else
                {
                    //绑定父订单
                    wos.ForEach(o => o.ParentOrder_Id = command.ParentOrder);

                    wos.ForEach(wo => platform.Submit(wo));
                }


                if (_taskList_CreateAndAssign.Count > 0)
                {
                    Task.WaitAll(_taskList_CreateAndAssign.ToArray());

                    foreach (var _task in _taskList_CreateAndAssign)
                    {
                        if (!_task.Result.Succeeded)
                            throw new Exception("调用平台创建并绑定序列号失败！" + _task.Result.Error.ErrorMessage);
                    }

                    var serialNumberInfos = platform.Query<ISerialNumberInfo>().Where(o => command.SerialNumberCodes.Contains(o.No)).ToList();
                    if (serialNumberInfos.Count > 0)
                    {
                        serialNumberInfos.ForEach(o => o.IsUsed = true);

                        platform.BulkImport(serialNumberInfos, new BulkImportOptions());
                    }
                }

                if (_taskList_Assign.Count > 0)
                {
                    Task.WaitAll(_taskList_Assign.ToArray());

                    foreach (var _task in _taskList_Assign)
                    {
                        if (!_task.Result.Succeeded)
                            throw new Exception("调用平台绑定序列号失败！" + _task.Result.Error.ErrorMessage);
                    }
                }

                //响应
                return new CreateFlowCards.Response() { Ids = ids };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateFlowCards.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
