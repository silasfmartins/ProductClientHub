using System;
using System.Collections.Generic;
using System.Text;

namespace ProductClientHub.Communication.Responses
{
    public class ResponseShortProductJson
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = String.Empty;
    }
}
