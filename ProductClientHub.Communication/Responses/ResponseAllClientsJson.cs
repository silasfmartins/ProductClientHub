using System;
using System.Collections.Generic;
using System.Text;

namespace ProductClientHub.Communication.Responses
{
    public class ResponseAllClientsJson
    {
        public List<ResponseShortClientJson> Clients { get; set; } = [];
    }
}
