using System;

namespace Bumbo.Web.ViewModels
{
    public class RequestErrorViewModel
    {
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
