using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ProgressbarPoc
{
    public class Progress
    {
        public Progress()
        {

        }
        public void Add(ProgressStep step)
        {
            foreach (var s in Steps)
            {
                if (s.Status != ProgressStatus.Error)
                    s.Status = ProgressStatus.Completed;
            }
            Steps.Clear();
            Steps.Add(step);
        }



        private List<ProgressStep> _Steps;
        public List<ProgressStep> Steps
        {
            get
            {
                if (_Steps == null)
                    _Steps = new List<ProgressStep>();
                return _Steps;
            }

            set
            {
                _Steps = value;
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
          //  sb.Append("<table>");
            foreach (var step in Steps)
            {
                //sb.Append(string.Format("<tr><td>{0}&nbsp;&nbsp;</td><td>{1}&nbsp;&nbsp;-</td><td>{2}</td></tr>",
                //    step.Status == ProgressStatus.Completed ? "<img src='icons/check.ico' alt='' height='20px' />"
                //    : step.Status == ProgressStatus.InProgress ? "<img src='icons/loading.gif' alt='' height='20px' />"
                //    : step.Status == ProgressStatus.Error ? "<img src='icons/error.png' alt='' height='20px' />" : "UNKNOWN",
                //    step.StartTime.ToString("hh:mm tt"),
                //    step.Message));

                //sb.Append(" <p><code>PT13376</code></p> ");
                //sb.Append("    <div class='progress'> ");
                //sb.Append("      <div class='progress-bar bg-primary progress-bar-striped' role='progressbar' aria-valuenow='40' aria-valuemin='0' aria-valuemax='100' style='width: " + ProgressStatus.Message + "%'> ");
                //sb.Append("         <span class='sr-only'>40% Complete (success)</span> ");
                //sb.Append("    </div> ");
                //sb.Append("     </div> ");
                sb.Append(step.Paycode + "*" + step.Width);
            }
           // return ProgressStatus.Paycode + "*" + ProgressStatus.Width;
           // sb.Append("</table>");
            return sb.ToString();
        }
        public void Dispose()
        {
            GC.Collect();
        }
    }

    public enum ProgressStatus
    {
        Error = 100,
        InProgress,
        Completed,
        Message,
        Paycode,
        Width
    }

    public class ProgressStep
    {
        public ProgressStep(string paycode, string width, string msg, ProgressStatus status, string flag = "")
        {
            if (flag != "")
            {
                flag = GetHiddenField(flag);
            }
            else if (status == ProgressStatus.Error)
            {
                flag = GetHiddenField("000ABORT_CHECK000");
            }

            StartTime = DateTime.Now;
            Message = msg;
            Status = status;
            Paycode = paycode;
            Width = width;
        }
        public string Message { get; private set; }
        public string Paycode { get; private set; }
        public string Width { get; private set; }

        public DateTime StartTime { get; private set; }
        public ProgressStatus Status { get; set; }

        string GetHiddenField(string flag)
        {
            return "<div hidden='hidden'>" + flag + "</div>";
        }
    }

}