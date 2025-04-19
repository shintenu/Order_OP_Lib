using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Types;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Events;
using Siemens.SimaticIT.U4DM.MasterData.FB_MS_BOP.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.MasterData.MAT_MS.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.UADM.MasterData.FB_MS_MAT.MSModel.DataModel.ProjectionModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Siemens.SimaticIT.OperationalData.MAT_OP.OPModel.DataModel;
using Siemens.SimaticIT.UADM.OperationalData.FB_OP_MAT.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotProductionOrderToFlowCardHandlerShell
    {
        /// <summary>
        /// 分配生产订单任务--流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns>流转卡</returns>
        [HandlerEntryPoint]
        private AllotProductionOrderToFlowCard.Response AllotProductionOrderToFlowCardHandler(AllotProductionOrderToFlowCard command)
        {
            try
            {
                var CurrentUser = platform.Principal.Identity;


                CreateFlowCards cmd = new CreateFlowCards();


                //查询生产订单
                var productionOrder = platform.GetEntity<IProductionOrder>(command.Id);

                //无物料订单
                if (command.MaterialId.HasValue)
                {
                    var material = platform.ProjectionQuery<IMaterial>().Where(o => o.Id == command.MaterialId).FirstOrDefault();

                    //填了序列号/批次号
                    if (!string.IsNullOrEmpty(command.Code))
                    {

                        var materialTrackingUnit = platform.Query<IMaterialTrackingUnit>().Where(o => o.Code == command.Code).FirstOrDefault();

                        if (materialTrackingUnit == null)
                        {
                            if (command.ProductionTypeNId.Contains("Serialized"))
                                throw new Exception("父序列号<" + command.Code + ">不存在!");
                            else
                                throw new Exception("父批次号<" + command.Code + ">不存在!");
                        }
                        else
                        {
                            command.SerialNumberCodes = new List<string> { command.Code };
                        }


                        //查询父订单
                        var dm_materialTrackingUnit = platform.Query<IDM_MaterialTrackingUnit>().Where(o => o.MaterialTrackingUnit_Id == materialTrackingUnit.Id).FirstOrDefault();

                        var producedMaterialItem = platform.Query<IProducedMaterialItem>().Include("WorkOrder").Where(o => o.DM_MaterialTrackingUnit == dm_materialTrackingUnit.Id && !o.WorkOrder.ParentOrder_Id.HasValue).FirstOrDefault();

                        cmd.ParentOrder = producedMaterialItem?.WorkOrder_Id;
                    }
                    else
                    {
                        if (command.ProductionTypeNId.Contains("Serialized"))
                        {
                            var code = NumberHelper.GenerateSerialNumber(platform, material.NId);

                            command.SerialNumberCodes = new List<string> { code };
                        }
                        else
                        {

                        }
                    }
                }

                //创建流转卡
                cmd.BaselineUId = command.BaselineUId;
                //cmd.PlanWorkOrderId = command.Id;
                cmd.ProductionTypeNId = command.ProductionTypeNId;
                cmd.ERPOrder = productionOrder.No;
                cmd.Qty = command.AllotQty;
                cmd.Users = command.Users;
                cmd.DueDate = command.DueDate;
                cmd.EstimatedStartTime = command.EstimatedStartTime;
                cmd.EstimatedEndTime = command.EstimatedEndTime;
                cmd.TeamNId = command.TeamNId;
                cmd.TeamNId_QI = command.TeamNId_QI;
                cmd.ProductionOrderId = command.Id;
                cmd.Users_QI = command.Users_QI;
                cmd.WorkOrdersData = new List<AsPlannedWorkOrder>();
                cmd.SerialNumberCodes = command.SerialNumberCodes;

                cmd.FlowCardType = command.FlowCardType;

                //修改生产订单字段【TurntoPlanWoQty】已转流转卡数量与状态
                productionOrder.TurntoPlanWoQty = productionOrder.TurntoPlanWoQty + command.AllotQty;
                productionOrder.Status = new StatusType { StateMachineNId = "ProductionOrderLifecycle", StatusNId = "Released" };
                //更新生产订单
                platform.Submit(productionOrder);

                //创建流转卡
                var resp = platform.CallCommand<CreateFlowCards, CreateFlowCards.Response>(cmd);
                if (!resp.Succeeded)
                    throw new Exception(resp.Error.ErrorMessage);


                //流转卡触发事件
                var t1 = platform.FireEvent(new OnWorkOrderCreated() { Ids = resp.Ids }, new EventEnvelope() { UserField1 = productionOrder.No, UserField2 = cmd.TeamNId, UserField3 = cmd.TeamNId_QI });


                //响应
                return new AllotProductionOrderToFlowCard.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new AllotProductionOrderToFlowCard.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
