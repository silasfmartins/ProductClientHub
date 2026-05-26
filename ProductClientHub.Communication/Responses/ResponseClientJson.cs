using System;
using System.Collections.Generic;
using System.Text;

namespace ProductClientHub.Communication.Responses
{
    public class ResponseClientJson
    {
        public Guid id { get; set; }

        public string Name { get; set; } = String.Empty;

        public string Email { get; set; } = String.Empty;

        public List<ResponseShortProductJson> Products { get; set; } = [];
    }
}
