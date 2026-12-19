using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluxerFramework.API
{
    internal interface IResolvable
    {
        Optional<ApplicationCommandInteractionDataResolved> Resolved { get; }
    }
}
