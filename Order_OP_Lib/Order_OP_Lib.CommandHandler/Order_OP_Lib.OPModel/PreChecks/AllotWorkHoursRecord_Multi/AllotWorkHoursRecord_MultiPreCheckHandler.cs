
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Siemens.SimaticIT.UADM.MasterData.FB_MS_MAT.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.U4DM.RD.FB.ReferenceData.ConfigKey.RFModel.DataModel.ProjectionModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotWorkHoursRecord_MultiPreCheckHandlerShell
    {
        /// <summary>
        /// 分配工时--批量
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse AllotWorkHoursRecord_MultiPreCheckHandler(AllotWorkHoursRecord_Multi command)
        {
            var response = new PreCheckResponse();
            var ids = command.WorkHourParameterTypes.Select(o => o.Id);
            var workHoursRecord = platform.Query<IWorkHoursRecord>().Where(o => ids.Contains(o.Id)).ToList();
            if (workHoursRecord.Count() != ids.Count())
            {
                response.SetError(-1, "Ids中包含了不存在的工时记录Id！");
                return response;
            }
            //标准工时记录
            var workHoursRecord_base = workHoursRecord.Count(o => o.WorkExceptionId == Guid.Empty || o.WorkExceptionId == null);
            if (workHoursRecord_base > 0)
            {
                var hours = command.WorkHourParameterTypes.Sum(o => o.WorkHour);
                var record = workHoursRecord.FirstOrDefault();
                //查询流转卡
                var workOrder = platform.GetEntity<IWorkOrder>(record.FlowCard_Id.Value);
                var dm_material = platform.ProjectionQuery<IDM_Material>().Include("Material").Where(o => o.Id == workOrder.FinalMaterial).FirstOrDefault();
                var materialNId = dm_material.Material.NId;
                var key_name = "WorkHours_" + materialNId;
                var config = platform.ProjectionQuery<IConfigurationKey>().Where(o => o.NId == key_name).FirstOrDefault();
                if (config == null)
                    response.SetError(-1, "产品 <" + dm_material.Material.NId + "> 尚未配置标准工时（" + key_name + "）！");

                decimal hours_config = Convert.ToDecimal(config.Val);

                if (hours > hours_config)
                    response.SetError(-1, "工时总计（" + hours + "）大于标准工时（" + config.Val + "）！");
            }
            return response;
        }
    }
}
