using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Siemens.SimaticIT.SDK.Diagnostics.Tracing;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class EditWorkOrderAsFlowCardAfterUploadFileHandlerShell 
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private EditWorkOrderAsFlowCardAfterUploadFile.Response EditWorkOrderAsFlowCardAfterUploadFileHandler(EditWorkOrderAsFlowCardAfterUploadFile command)
        {
            ITracer tracer = platform.Tracer;
            try
            {
                var CurrentUser = platform.Principal.Identity;

                var wo = platform.Query<IWorkOrder>().Include("Facets").Where(x => x.Id == command.Id).FirstOrDefault();
                
                if (command.FlowCardFct != null)
                {
                    var readFacet = wo.Facets.OfType<IFlowCardFct>().SingleOrDefault();

                    if (readFacet == null)
                    {
                        var createFlowCardFct = platform.Create<IFlowCardFct>();

                        if (!string.IsNullOrEmpty(command.FlowCardFct.FileIds))
                            createFlowCardFct.FileIds = command.FlowCardFct.FileIds;
                        
                        wo.Facets.Add(createFlowCardFct);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(command.FlowCardFct.FileIds))
                            readFacet.FileIds = command.FlowCardFct.FileIds;
                    }
                }

                platform.Submit(wo);

                //œÏ”¶
                return new EditWorkOrderAsFlowCardAfterUploadFile.Response() { };
            }
            catch (Exception ex)
            {
                //œÏ”¶
                return new EditWorkOrderAsFlowCardAfterUploadFile.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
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
